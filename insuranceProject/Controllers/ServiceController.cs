using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using insuranceProject.Models.DataModels;
using insuranceProject.Services;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace insuranceProject.Controllers
{
    public class ServiceController : Controller
    {
        SigortaProjectDbEntities db = new SigortaProjectDbEntities();
        public ActionResult Index()
        {
            var values=db.TblService.ToList();
            return View(values);
        }

        [HttpGet]
        public ActionResult CreateService()
        {
            return View();
        }

        // AJAX endpoint: prompt alır, HF çağırır, resmi sunucuya kaydeder, relative URL döner.
        [HttpPost]
        public async Task<ActionResult> GenerateImage(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                Response.StatusCode = 400;
                return Json(new { success = false, error = "Prompt boş olamaz." });
            }

            try
            {
                var apiKey = System.Configuration.ConfigurationManager.AppSettings["HuggingFaceApiKey"];
                var modelId = System.Configuration.ConfigurationManager.AppSettings["HuggingFaceModel"] ?? "black-forest-labs/FLUX.1-dev";

                if (string.IsNullOrEmpty(apiKey))
                {
                    Response.StatusCode = 500;
                    return Json(new { success = false, error = "HuggingFace API anahtarı Web.config'te bulunamadı." });
                }

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

                    var endpoint = $"https://api-inference.huggingface.co/models/{modelId}";
                    var payload = new
                    {
                        inputs = prompt,
                        options = new { wait_for_model = true },
                        parameters = new { guidance_scale = 7.5, width = 1024, height = 1024, num_inference_steps = 28 }
                    };

                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    var resp = await client.PostAsync(endpoint, content);
                    var respText = await resp.Content.ReadAsStringAsync();
                    var ct = resp.Content.Headers.ContentType?.MediaType ?? "";

                    if (!resp.IsSuccessStatusCode)
                    {
                        // detaylı dön -> frontend veya network tab'de gör
                        Response.StatusCode = (int)resp.StatusCode;
                        return Json(new { success = false, error = $"API isteği başarısız: {(int)resp.StatusCode} {resp.ReasonPhrase}", detail = respText });
                    }

                    byte[] imageBytes = null;
                    string contentType = ct;

                    // 1) Direkt image/* ise
                    if (ct.StartsWith("image/"))
                    {
                        imageBytes = await resp.Content.ReadAsByteArrayAsync();
                    }
                    else
                    {
                        // 2) JSON döndüyse: çeşitli senaryoları sırayla dene
                        try
                        {
                            var j = JToken.Parse(respText);

                            // Eğer array döndüyse (["data:image..."] veya ["base64..."] veya ["http://..."])
                            if (j.Type == JTokenType.Array && j.HasValues)
                            {
                                var first = j[0].ToString();
                                if (first.StartsWith("data:image"))
                                {
                                    var comma = first.IndexOf(',');
                                    var b64 = first.Substring(comma + 1);
                                    imageBytes = Convert.FromBase64String(b64);
                                    contentType = first.Substring(5, first.IndexOf(';') - 5);
                                }
                                else if (first.StartsWith("http"))
                                {
                                    var dl = await client.GetAsync(first);
                                    dl.EnsureSuccessStatusCode();
                                    imageBytes = await dl.Content.ReadAsByteArrayAsync();
                                    contentType = dl.Content.Headers.ContentType?.MediaType ?? "image/png";
                                }
                                else
                                {
                                    // olası raw base64 without mime
                                    try { imageBytes = Convert.FromBase64String(first); contentType = "image/png"; } catch { imageBytes = null; }
                                }
                            }
                            else if (j.Type == JTokenType.Object)
                            {
                                // Common keys: generated_images, output, images
                                var keysToTry = new[] { "generated_images", "output", "images", "result", "data" };
                                bool found = false;
                                foreach (var key in keysToTry)
                                {
                                    var token = j[key];
                                    if (token == null) continue;
                                    if (token.Type == JTokenType.Array && token.HasValues)
                                    {
                                        var first = token[0].ToString();
                                        if (first.StartsWith("data:image"))
                                        {
                                            var comma = first.IndexOf(',');
                                            var b64 = first.Substring(comma + 1);
                                            imageBytes = Convert.FromBase64String(b64);
                                            contentType = first.Substring(5, first.IndexOf(';') - 5);
                                            found = true;
                                            break;
                                        }
                                        else if (first.StartsWith("http"))
                                        {
                                            var dl = await client.GetAsync(first);
                                            dl.EnsureSuccessStatusCode();
                                            imageBytes = await dl.Content.ReadAsByteArrayAsync();
                                            contentType = dl.Content.Headers.ContentType?.MediaType ?? "image/png";
                                            found = true;
                                            break;
                                        }
                                        else
                                        {
                                            // raw base64 candidate
                                            try { imageBytes = Convert.FromBase64String(first); contentType = "image/png"; found = true; break; } catch { }
                                        }
                                    }
                                    else if (token.Type == JTokenType.String)
                                    {
                                        var s = token.ToString();
                                        if (s.StartsWith("data:image"))
                                        {
                                            var comma = s.IndexOf(',');
                                            var b64 = s.Substring(comma + 1);
                                            imageBytes = Convert.FromBase64String(b64);
                                            contentType = s.Substring(5, s.IndexOf(';') - 5);
                                            found = true;
                                            break;
                                        }
                                        else if (s.StartsWith("http"))
                                        {
                                            var dl = await client.GetAsync(s);
                                            dl.EnsureSuccessStatusCode();
                                            imageBytes = await dl.Content.ReadAsByteArrayAsync();
                                            contentType = dl.Content.Headers.ContentType?.MediaType ?? "image/png";
                                            found = true;
                                            break;
                                        }
                                        else
                                        {
                                            try { imageBytes = Convert.FromBase64String(s); contentType = "image/png"; found = true; break; } catch { }
                                        }
                                    }
                                }

                                if (!found)
                                {
                                    // fallback: raw response içinde "data:image" ara
                                    var idx = respText.IndexOf("data:image");
                                    if (idx >= 0)
                                    {
                                        var commaIdx = respText.IndexOf(',', idx);
                                        if (commaIdx > idx)
                                        {
                                            var meta = respText.Substring(idx, commaIdx - idx);
                                            var rest = respText.Substring(commaIdx + 1);
                                            var endQuote = rest.IndexOf('"');
                                            if (endQuote > -1) rest = rest.Substring(0, endQuote);
                                            var b64 = rest;
                                            imageBytes = Convert.FromBase64String(b64);
                                            contentType = meta.Split(';')[0].Replace("data:", "");
                                        }
                                    }
                                }
                            }
                            else if (j.Type == JTokenType.String)
                            {
                                var s = j.ToString();
                                if (s.StartsWith("data:image"))
                                {
                                    var comma = s.IndexOf(',');
                                    var b64 = s.Substring(comma + 1);
                                    imageBytes = Convert.FromBase64String(b64);
                                    contentType = s.Substring(5, s.IndexOf(';') - 5);
                                }
                                else if (s.StartsWith("http"))
                                {
                                    var dl = await client.GetAsync(s);
                                    dl.EnsureSuccessStatusCode();
                                    imageBytes = await dl.Content.ReadAsByteArrayAsync();
                                    contentType = dl.Content.Headers.ContentType?.MediaType ?? "image/png";
                                }
                                else
                                {
                                    try { imageBytes = Convert.FromBase64String(s); contentType = "image/png"; } catch { imageBytes = null; }
                                }
                            }
                        }
                        catch (Exception parseEx)
                        {
                            // parse hatası: bırak, aşağıdaki kontrol imageBytes==null ile yakalar
                            System.Diagnostics.Debug.WriteLine("HF parse error: " + parseEx.ToString());
                        }
                    } // end else JSON handling

                    if (imageBytes == null || imageBytes.Length == 0)
                    {
                        Response.StatusCode = 500;
                        return Json(new { success = false, error = "Görsel üretilemedi (unknown response format).", detail = respText });
                    }

                    // uzantı belirle (C#7 uyumlu)
                    string ext;
                    switch (contentType)
                    {
                        case "image/jpeg":
                        case "image/jpg":
                            ext = ".jpg";
                            break;
                        case "image/webp":
                            ext = ".webp";
                            break;
                        case "image/png":
                            ext = ".png";
                            break;
                        default:
                            ext = ".png";
                            break;
                    }

                    var folder = Server.MapPath("~/Uploads/Services/");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    var fileName = Guid.NewGuid().ToString() + ext;
                    var fullPath = Path.Combine(folder, fileName);
                    System.IO.File.WriteAllBytes(fullPath, imageBytes);
                    System.Diagnostics.Debug.WriteLine("AI Görsel Kaydedildi: " + fullPath);
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Dosya gerçekten oluşturuldu.");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("❌ Dosya bulunamadı: " + fullPath);
                    }

                    var relativeUrl = Url.Content("~/Uploads/Services/" + fileName);
                    return Json(new { success = true, imageUrl = relativeUrl });
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, error = "Sunucu hatası: " + ex.Message, detail = ex.ToString() });
            }
        }

        // Formdan gelen kaydetme
        [HttpPost]
        public ActionResult CreateService(string Title, string Description, string ImageUrl)
        {
            if (string.IsNullOrEmpty(Title))
            {
                TempData["Error"] = "Başlık gerekli.";
                return View();
            }

            var serv = new TblService
            {
                ServiceName = Title,
                ServiceDescripton = Description, // 👈 dikkat! Modelde böyle tanımlı
                ServiceIcon = ImageUrl
            };

            db.TblService.Add(serv); // 👈 senin koda eksik olan bu satır!
            try
            {
                var result = db.SaveChanges();
                System.Diagnostics.Debug.WriteLine("Kaydedilen kayıt sayısı: " + result);
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine("❌ Property: " + ve.PropertyName + " Error: " + ve.ErrorMessage);
                    }
                }
                // throw;
                return View();
            }

            return RedirectToAction("Index");
        }
    }
}
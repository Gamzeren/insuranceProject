using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace insuranceProject.Services
{
    public class HuggingFaceService
    {
        private readonly string apiKey;
        private readonly string modelId;
        private readonly HttpClient client;

        public HuggingFaceService()
        {
            apiKey = ConfigurationManager.AppSettings["HuggingFaceApiKey"];
            modelId = ConfigurationManager.AppSettings["HuggingFaceModel"] ?? "black-forest-labs/FLUX.1-dev";
            client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            // Accept any, we'll inspect response content-type
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));
        }

        /// <summary>
        /// Prompt'u gönderir, response'tan image bytes ve content-type döner.
        /// </summary>
        public async Task<(byte[] ImageBytes, string ContentType)> GenerateImageAsync(string prompt, int timeoutSeconds = 120)
        {
            var endpoint = $"https://api-inference.huggingface.co/models/{modelId}";

            var payload = new
            {
                inputs = prompt,
                // ops: wait_for_model true -> HF bekler modelin yüklenmesini
                options = new { wait_for_model = true },
                // parameters: provider/model bazlı değişir (isteğe göre ayarlayabilirsin)
                parameters = new { guidance_scale = 7.5, width = 1024, height = 1024, num_inference_steps = 28 }
            };

            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync(endpoint, content);

            if (!resp.IsSuccessStatusCode)
            {
                var txt = await resp.Content.ReadAsStringAsync();
                throw new Exception($"HuggingFace API error ({(int)resp.StatusCode}): {txt}");
            }

            var ct = resp.Content.Headers.ContentType?.MediaType ?? "";

            // CASE A: Direkt image bytes (content-type image/png, image/jpeg...)
            if (ct.StartsWith("image/"))
            {
                var bytes = await resp.Content.ReadAsByteArrayAsync();
                return (bytes, ct);
            }

            // CASE B: JSON returned (inspect for base64 or url inside)
            var respTxt = await resp.Content.ReadAsStringAsync();
            try
            {
                var j = JToken.Parse(respTxt);

                // common patterns:
                // - output: [ "data:image/png;base64,..." ] OR ["https://..."]
                // - generated_images, images, output
                string base64Data = null;
                string url = null;

                // search in common keys
                var candidates = new[] { "output", "generated_images", "images", "result", "data" };
                foreach (var key in candidates)
                {
                    var token = j[key];
                    if (token != null)
                    {
                        if (token.Type == JTokenType.Array && token.HasValues)
                        {
                            var first = token[0].ToString();
                            if (first.StartsWith("data:image"))
                                base64Data = first;
                            else if (first.StartsWith("http"))
                                url = first;
                            break;
                        }
                        else if (token.Type == JTokenType.String)
                        {
                            var s = token.ToString();
                            if (s.StartsWith("data:image")) base64Data = s;
                            else if (s.StartsWith("http")) url = s;
                            break;
                        }
                    }
                }

                // fallback: look for any "data:image" in entire JSON string
                if (base64Data == null)
                {
                    var idx = respTxt.IndexOf("data:image");
                    if (idx >= 0)
                    {
                        var start = idx;
                        var commaIdx = respTxt.IndexOf(',', idx);
                        if (commaIdx > start)
                        {
                            var prefix = respTxt.Substring(start, commaIdx - start);
                            var rest = respTxt.Substring(commaIdx + 1);
                            // try to trim at closing quote
                            var endQuote = rest.IndexOf('"');
                            if (endQuote > -1) rest = rest.Substring(0, endQuote);
                            base64Data = prefix + "," + rest;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(base64Data))
                {
                    // base64 string like "data:image/png;base64,AAAA..."
                    var comma = base64Data.IndexOf(',');
                    var meta = base64Data.Substring(0, comma);
                    var b64 = base64Data.Substring(comma + 1);
                    var bytes = Convert.FromBase64String(b64);
                    var ctype = meta.Split(';')[0].Replace("data:", "");
                    return (bytes, ctype);
                }

                if (!string.IsNullOrEmpty(url))
                {
                    // download url
                    var dl = await client.GetAsync(url);
                    dl.EnsureSuccessStatusCode();
                    var bytes = await dl.Content.ReadAsByteArrayAsync();
                    var ctype = dl.Content.Headers.ContentType?.MediaType ?? "image/png";
                    return (bytes, ctype);
                }
            }
            catch (Exception)
            {
                // parsing JSON failed, will throw below
            }

            // if we get here, unknown response format
            throw new Exception("HuggingFace returned an unexpected response (not image / base64 / url). Raw: " + respTxt.Substring(0, Math.Min(500, respTxt.Length)));
        }
    }
}
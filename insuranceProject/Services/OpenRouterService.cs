using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;

namespace insuranceProject.Services
{
    public class OpenRouterService
    {
        private readonly string apiKey;
        private readonly string endpoint = "https://openrouter.ai/api/v1/chat/completions";
        private readonly string model;

        public OpenRouterService()
        {
            apiKey = ConfigurationManager.AppSettings["OpenRouterApiKey"];
            model = ConfigurationManager.AppSettings["OpenRouterModel"] ?? "gpt-4o-mini";
        }

        public async Task<string> GenerateQuestionAsync(string prompt)
        {
            return await CallAIAsync($"Bana sadece bir soru üret. Konu: {prompt}");
        }

        public async Task<string> GenerateAnswerAsync(string question)
        {
            return await CallAIAsync($"Bu soruya kısa ve net bir cevap üret: {question}");
        }

        private async Task<string> CallAIAsync(string prompt)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var body = new
                {
                    model = model,
                    messages = new object[]
                    {
                        new { role = "user", content = prompt }
                    },
                    max_tokens = 500,
                    temperature = 0.7
                };

                var jsonBody = JsonConvert.SerializeObject(body);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(endpoint, content);
                var respText = await response.Content.ReadAsStringAsync();

                Console.WriteLine("OpenRouter Response: " + respText);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"AI hata: {respText}");
                }

                dynamic result = JsonConvert.DeserializeObject(respText);
                string message = result.choices[0].message.content.ToString();
                return message.Trim();
            }
        }

    }
}
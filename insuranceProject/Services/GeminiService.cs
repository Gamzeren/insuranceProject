using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace insuranceProject.Services
{
    public class GeminiService
    {
        private readonly string apiKey;
        private readonly string endpoint = "https://openrouter.ai/api/v1/chat/completions";

        public GeminiService()
        {
            apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
        }
    }
}
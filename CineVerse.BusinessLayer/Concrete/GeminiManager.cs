using CineVerse.BusinessLayer.Abstract;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace CineVerse.BusinessLayer.Concrete
{
    public class GeminiManager : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public GeminiManager(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> TAskAsync(string prompt)
        {
            // 1. Adres
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_configuration["AiSettings:Model"]}:generateContent";

            // 2. İsteği hazırla
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("x-goog-api-key", _configuration["AiSettings:ApiKey"]);
            request.Content = JsonContent.Create(new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            });

            // 3. Gönder ve bekle
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            // 4. Cevabın içinden yazıyı al
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            return json.GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";
        }
    }
}
using CineVerse.BusinessLayer.Abstract;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using System.Net;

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
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_configuration["AiSettings:Model"]}:generateContent";

            for (var attempt = 1; ; attempt++)
            {
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("x-goog-api-key", _configuration["AiSettings:ApiKey"]);
                request.Content = JsonContent.Create(new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = prompt } } }
                    },
                    generationConfig = new { responseMimeType = "application/json" }
                });

                var response = await _httpClient.SendAsync(request);

                // Sunucu yoğunsa 2 saniye bekleyip tekrar dene (en fazla 3 kere)
                if (response.StatusCode == HttpStatusCode.ServiceUnavailable && attempt < 3)
                {
                    await Task.Delay(2000);
                    continue;
                }

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadFromJsonAsync<JsonElement>();

                // Cevap birkaç parça gelebilir, hepsini birleştir
                var parts = json.GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")
                    .EnumerateArray()
                    .Select(x => x.GetProperty("text").GetString());

                return string.Join("", parts);
            }
        }
    }
}
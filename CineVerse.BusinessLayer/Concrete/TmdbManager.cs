using CineVerse.BusinessLayer.Abstract;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CineVerse.BusinessLayer.Concrete
{
    public class TmdbManager : ITmdbService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public TmdbManager(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string?> TGetPersonPhotoUrlAsync(string fullName)
        {
            var url = "https://api.themoviedb.org/3/search/person?query=" + Uri.EscapeDataString(fullName);

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _configuration["Tmdb:AccessToken"]);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            foreach (var person in json.GetProperty("results").EnumerateArray())
            {
                var name = person.GetProperty("name").GetString();
                var department = person.GetProperty("known_for_department").GetString();
                var photoPath = person.GetProperty("profile_path").GetString();

                // Başka birinin fotoğrafı gelmesin: adı aynı olan ve oyuncu olan kişi alınır
                if (IsSameName(name, fullName) && department == "Acting" && photoPath != null)
                {
                    return "https://image.tmdb.org/t/p/w300" + photoPath;
                }
            }

            return null;
        }

        // Büyük-küçük harf ve aksan farkını saymadan karşılaştırır
        private static bool IsSameName(string? first, string second)
        {
            return string.Compare(first, second, CultureInfo.InvariantCulture,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0;
        }
    }
}

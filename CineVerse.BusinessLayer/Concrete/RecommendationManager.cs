using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Ai;
using CineVerse.EntityLayer.Entities;
using System.Globalization;
using System.Text.Json;

namespace CineVerse.BusinessLayer.Concrete
{
    public class RecommendationManager : IRecommendationService
    {
        private readonly IMovieDal _movieDal;
        private readonly IAiService _aiService;

        public RecommendationManager(IMovieDal movieDal, IAiService aiService)
        {
            _movieDal = movieDal;
            _aiService = aiService;
        }

        

        public async Task<List<MovieRecommendation>> TRecommendAsync(string request)
        {
            var movies = GetActiveMovies();
            var movieList = CreateMovieList(movies);
            var language = GetLanguage();

            var prompt = $$"""
                    Sen CineVerse sitesinin film öneri asistanısın.
                    Kurallar:
                        - Sadece aşağıdaki listedeki filmlerden öner.
                        - En fazla 4 film öner.
                        - Her film için neden önerdiğini {{language}} tek cümleyle açıkla.
                        - Uygun film yoksa boş liste döndür: []

                    Cevabı sadece şu JSON formatında ver:
                    [{ "movieId": 12, "reason": "Öneri nedeni" }]

                    Film listesi (Id | Ad | Kategori | Yıl | Süre | Puan):
                        {{movieList}}

                    Kullanıcının isteği: {{request}}
                    """;

            var answer = await _aiService.TAskAsync(prompt);

            var recommendations = JsonSerializer.Deserialize<List<MovieRecommendation>>(answer, JsonSerializerOptions.Web) ?? [];

            foreach (var item in recommendations)
            {
                item.Movie = movies.FirstOrDefault(x => x.MovieId == item.MovieId);
            }

            return recommendations.Where(x => x.Movie != null).ToList();
        }

        // İki kişinin isteğine de uyan filmleri bulur
        public async Task<List<MovieMatch>> TMatchAsync(string firstRequest, string secondRequest)
        {
            var movies = GetActiveMovies();
            var movieList = CreateMovieList(movies);
            var language = GetLanguage();

            var prompt = $$"""
                    Sen CineVerse sitesinin film öneri asistanısın. Birlikte film izleyecek iki kişiye ortak film bul.
                    Kurallar:
                        - Sadece aşağıdaki listedeki filmlerden öner.
                        - Her zaman 3 film öner. İstekler birbirine zıt olabilir, bu normal: ikisine de tam uyan film yoksa en iyi orta yolu bulan filmleri seç.
                        - Bir filmin kategorisi istekle aynı olmak zorunda değil; konusunu, temposunu ve süresini de düşün. Örneğin aksiyon filminde güçlü bir aşk hikâyesi olabilir.
                        - Birini tamamen memnun edip diğerini yok sayma.
                        - score: filmin iki kişiye birlikte ne kadar uyduğu, 0 ile 100 arasında tam sayı. Gerçekçi ol, orta yol olan filme düşük puan verebilirsin.
                        - firstReason: filmin 1. kişiye neden uyduğu, {{language}} tek kısa cümle.
                        - secondReason: filmin 2. kişiye neden uyduğu, {{language}} tek kısa cümle.
                        - Sadece isteklerden biri filmle ilgili değilse veya anlamsızsa boş liste döndür: []

                    Cevabı sadece şu JSON formatında ver:
                    [{ "movieId": 12, "score": 85, "firstReason": "Neden", "secondReason": "Neden" }]

                    Film listesi (Id | Ad | Kategori | Yıl | Süre | Puan):
                        {{movieList}}

                    1. kişinin isteği: {{firstRequest}}
                    2. kişinin isteği: {{secondRequest}}
                    """;

            var answer = await _aiService.TAskAsync(prompt);

            var matches = JsonSerializer.Deserialize<List<MovieMatch>>(answer, JsonSerializerOptions.Web) ?? [];

            foreach (var item in matches)
            {
                item.Movie = movies.FirstOrDefault(x => x.MovieId == item.MovieId);
                item.Score = Math.Clamp(item.Score, 0, 100);
            }

            return matches
                .Where(x => x.Movie != null)
                .OrderByDescending(x => x.Score)
                .Take(3)
                .ToList();
        }

        private List<Movie> GetActiveMovies()
        {
            return _movieDal.GetAllMoviesWithGenres()
                .Where(x => x.MovieStatus)
                .ToList();
        }

        // Filmleri AI'ın okuyacağı satırlara çevirir
        private static string CreateMovieList(List<Movie> movies)
        {
            return string.Join("\n", movies.Select(x =>
                $"{x.MovieId} | {x.MovieTitle} ({x.MovieOriginalTitle}) | {x.Genre?.GenreTitle} | {x.MovieReleaseDate.Year} | {x.MovieDuration} dk | IMDb {x.MovieImdbRating}"));
        }

        // Öneri nedenleri ziyaretçinin seçtiği dilde yazılsın
        private static string GetLanguage()
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "İngilizce" : "Türkçe";
        }
    }
}
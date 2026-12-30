using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Ai;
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
            var movies = _movieDal.GetAllMoviesWithGenres()
                .Where(x => x.MovieStatus)
                .ToList();

            var movieList = string.Join("\n", movies.Select(x =>
                $"{x.MovieId} | {x.MovieTitle} ({x.MovieOriginalTitle}) | {x.Genre?.GenreTitle} | {x.MovieReleaseDate.Year} | {x.MovieDuration} dk | IMDb {x.MovieImdbRating}"));

            // Öneri nedenleri ziyaretçinin seçtiği dilde yazılsın
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "İngilizce" : "Türkçe";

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
    }
}
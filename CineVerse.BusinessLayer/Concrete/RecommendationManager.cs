using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;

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

        public async Task<string> TRecommendAsync(string request)
        {
            var movies = _movieDal.GetAllMoviesWithGenres()
                .Where(x => x.MovieStatus);

            var movieList = string.Join("\n", movies.Select(x =>
                $"{x.MovieId} | {x.MovieTitle} ({x.MovieOriginalTitle}) | {x.Genre?.GenreTitle} | {x.MovieReleaseDate.Year} | {x.MovieDuration} dk | IMDb {x.MovieImdbRating}"));

            var prompt = $"""
                Sen CineVerse sitesinin film öneri asistanısın.
                Kurallar:
                - Sadece aşağıdaki listedeki filmlerden öner.
                - En fazla 4 film öner.
                - Her film için neden önerdiğini tek cümleyle açıkla.
                - Uygun film yoksa bunu söyle, film uydurma.

                Film listesi:
                {movieList}

                Kullanıcının isteği: {request}
                """;

            return await _aiService.TAskAsync(prompt);
        }
    }
}
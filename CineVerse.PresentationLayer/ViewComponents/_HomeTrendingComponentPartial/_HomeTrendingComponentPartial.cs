using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

public class _HomeTrendingComponentPartial : ViewComponent
{
    private readonly IMovieService _movieService;

    public _HomeTrendingComponentPartial(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public IViewComponentResult Invoke()
    {
        var movies = _movieService.TGetTrendingMovies(12);
        return View(movies);
    }
}
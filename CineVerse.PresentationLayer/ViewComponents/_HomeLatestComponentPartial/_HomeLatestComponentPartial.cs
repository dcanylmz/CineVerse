using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

public class _HomeLatestComponentPartial : ViewComponent
{
    private readonly IMovieService _movieService;

    public _HomeLatestComponentPartial(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public IViewComponentResult Invoke()
    {
        var movies = _movieService.TGetLatestMovies(12);
        return View(movies);
    }
}
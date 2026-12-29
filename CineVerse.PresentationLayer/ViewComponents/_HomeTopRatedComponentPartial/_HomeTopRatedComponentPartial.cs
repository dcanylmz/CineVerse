using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

public class _HomeTopRatedComponentPartial : ViewComponent
{
    private readonly IMovieService _movieService;

    public _HomeTopRatedComponentPartial(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public IViewComponentResult Invoke()
    {
        var movies = _movieService.TGetTopRatedMovies(12);
        return View(movies);
    }
}
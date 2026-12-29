using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace CineVerse.PresentationLayer.ViewComponents._HomeGenresComponentPartial
{
    public class _HomeGenresComponentPartial : ViewComponent
    {
        private readonly IGenreService _genreService;

        public _HomeGenresComponentPartial(IGenreService genreService)
        {
            _genreService = genreService;
        }

        public IViewComponentResult Invoke()
        {
            var genres = _genreService.TGetPopularGenres(8);
            return View(genres);
        }
        
    }
}

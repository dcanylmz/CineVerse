using CineVerse.EntityLayer.Entities;
using CineVerse.EntityLayer.Filters;

namespace CineVerse.PresentationLayer.Models
{
    public class MovieListViewModel
    {
        public List<Movie> Movies { get; set; }
        public List<Genre> Genres { get; set; }
        public MovieFilter Filter { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)Filter.PageSize);
    }
}
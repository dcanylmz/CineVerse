using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IMovieService : IGenericService<Movie>
    {
        public List<Movie> TGetAllMoviesWithGenres();
        public List<Movie> TGetTrendingMovies(int count);
        public List<Movie> TGetTopRatedMovies(int count);
        public List<Movie> TGetFeaturedMovies(int count);
        public List<Movie> TGetLatestMovies(int count);
        List<Movie> TGetFilteredMovies(string? search, int? genreId);

    }
}

using CineVerse.EntityLayer.Entities;
using CineVerse.EntityLayer.Filters;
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
        List<Movie> TGetSimilarMovies(int movieId, int? genreId, int count);
        List<Movie> TGetFilteredMovies(MovieFilter filter);
        int TGetFilteredMovieCount(MovieFilter filter);
        Movie? TGetMovieDetail(int id);
    }
}

using CineVerse.EntityLayer.Entities;
using System.Globalization;

namespace CineVerse.PresentationLayer
{
    public static class MovieExtensions
    {
        private static bool IsEnglish => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

        // Dil İngilizceyse ve İngilizcesi varsa onu, yoksa Türkçesini verir
        public static string DisplayTitle(this Movie movie)
        {
            return IsEnglish && !string.IsNullOrEmpty(movie.MovieOriginalTitle)
                ? movie.MovieOriginalTitle
                : movie.MovieTitle;
        }

        public static string DisplayDescription(this Movie movie)
        {
            return IsEnglish && !string.IsNullOrEmpty(movie.MovieDescriptionEn)
                ? movie.MovieDescriptionEn
                : movie.MovieDescription;
        }
    }
}

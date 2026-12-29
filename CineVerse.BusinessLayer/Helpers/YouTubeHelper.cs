using System.Text.RegularExpressions;

namespace CineVerse.BusinessLayer.Helpers
{
    public static class YouTubeHelper
    {
        public static string? GetEmbedUrl(string? url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return null;
            }

            var match = Regex.Match(url, @"(?:v=|youtu\.be/|embed/)([\w-]{11})");

            if (!match.Success)
            {
                return null;
            }

            return "https://www.youtube.com/embed/" + match.Groups[1].Value;
        }
    }
}
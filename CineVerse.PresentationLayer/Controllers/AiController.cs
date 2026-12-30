using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CineVerse.PresentationLayer.Controllers
{
    public class AiController : Controller
    {
        private readonly IRecommendationService _recommendationService;

        public AiController(IRecommendationService recommendationService)
        {
            _recommendationService = recommendationService;
        }

        public async Task<IActionResult> Index(string? prompt)
        {
            if (string.IsNullOrEmpty(prompt))
            {
                return Content("Adresin sonuna ?prompt=Merhaba yaz.");
            }

            try
            {
                var recommendations = await _recommendationService.TRecommendAsync(prompt);
                var lines = recommendations.Select(x => $"{x.Movie!.MovieTitle} → {x.Reason}");
                return Content(string.Join("\n", lines));
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                return Content("Asistan şu an cevap veremiyor, lütfen biraz sonra tekrar dene.");
            }
        }
    }
}
using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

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
                var answer = await _recommendationService.TRecommendAsync(prompt);
                return Content(answer);
            }
            catch (HttpRequestException)
            {
                return Content("Asistan şu an çok yoğun, lütfen biraz sonra tekrar dene.");
            }
        }
    }
}
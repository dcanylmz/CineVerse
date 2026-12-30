using CineVerse.BusinessLayer.Abstract;
using CineVerse.PresentationLayer.Models;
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
            var model = new AiViewModel { Prompt = prompt };

            if (string.IsNullOrWhiteSpace(prompt))
            {
                return View(model);
            }

            try
            {
                model.Recommendations = await _recommendationService.TRecommendAsync(prompt);

                if (!model.Recommendations.Any())
                {
                    model.Message = "Bu isteğe uygun film bulamadım. Başka bir şekilde sormayı dene.";
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                model.Message = "Asistan şu an cevap veremiyor, lütfen biraz sonra tekrar dene.";
            }

            return View(model);
        }
    }
}
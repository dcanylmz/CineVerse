using CineVerse.BusinessLayer.Abstract;
using CineVerse.PresentationLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Text.Json;

namespace CineVerse.PresentationLayer.Controllers
{
    public class AiController : Controller
    {
        private readonly IRecommendationService _recommendationService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AiController(IRecommendationService recommendationService, IStringLocalizer<SharedResource> localizer)
        {
            _recommendationService = recommendationService;
            _localizer = localizer;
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
                    model.Message = _localizer["Bu isteğe uygun film bulamadım. Başka bir şekilde sormayı dene."];
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                model.Message = _localizer["Asistan şu an cevap veremiyor, lütfen biraz sonra tekrar dene."];
            }

            return View(model);
        }
    }
}
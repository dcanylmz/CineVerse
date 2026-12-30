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
        private readonly IReviewAnalysisService _reviewAnalysisService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AiController(IRecommendationService recommendationService, IReviewAnalysisService reviewAnalysisService, IStringLocalizer<SharedResource> localizer)
        {
            _recommendationService = recommendationService;
            _reviewAnalysisService = reviewAnalysisService;
            _localizer = localizer;
        }

        // Film detayındaki "Yorumları özetle" düğmesi çağırır
        public async Task<IActionResult> ReviewSummary(int movieId)
        {
            string? summary = null;

            try
            {
                summary = await _reviewAnalysisService.TSummarizeAsync(movieId);
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException)
            {
                // Hata olursa aşağıdaki mesaj gösterilir
            }

            return Json(new { text = summary ?? _localizer["Özet şu an hazırlanamadı, lütfen biraz sonra tekrar dene."].Value });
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
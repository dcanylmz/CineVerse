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

        // Birlikte Ne İzleyelim: iki kişinin isteğine uyan ortak filmler
        public async Task<IActionResult> Together(string? firstName, string? firstRequest, string? secondName, string? secondRequest)
        {
            var model = new TogetherViewModel
            {
                FirstName = firstName,
                FirstRequest = firstRequest,
                SecondName = secondName,
                SecondRequest = secondRequest
            };

            if (string.IsNullOrWhiteSpace(firstRequest) || string.IsNullOrWhiteSpace(secondRequest))
            {
                return View(model);
            }

            try
            {
                model.Matches = await _recommendationService.TMatchAsync(firstRequest, secondRequest);

                if (!model.Matches.Any())
                {
                    model.Message = _localizer["İkinize de uyan bir film bulamadım. İsteklerinizi biraz değiştirip tekrar deneyin."];
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException)
            {
                model.Message = _localizer["Asistan şu an cevap veremiyor, lütfen biraz sonra tekrar dene."];
            }

            return View(model);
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
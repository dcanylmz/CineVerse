using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class AdminReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IReviewAnalysisService _reviewAnalysisService;

        public AdminReviewController(IReviewService reviewService, IReviewAnalysisService reviewAnalysisService)
        {
            _reviewService = reviewService;
            _reviewAnalysisService = reviewAnalysisService;
        }

        public IActionResult ReviewList()
        {
            var values = _reviewService.TGetAllWithDetails();
            return View(values);
        }
        [HttpPost]
        public IActionResult ChangeApproval(int id)
        {
            _reviewService.TChangeApproval(id);
            return RedirectToAction("ReviewList");
        }

        [HttpPost]
        public IActionResult ChangeSpoiler(int id)
        {
            _reviewService.TChangeSpoiler(id);
            return RedirectToAction("ReviewList");
        }

        [HttpPost]
        public async Task<IActionResult> AnalyzeReviews()
        {
            try
            {
                var count = await _reviewAnalysisService.TAnalyzeReviewsAsync();
                TempData["Success"] = count > 0
                    ? $"{count} yorum analiz edildi."
                    : "Analiz edilecek yeni yorum yok.";
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException)
            {
                TempData["Error"] = "Yapay zekâ şu an cevap veremiyor, lütfen biraz sonra tekrar dene.";
            }

            return RedirectToAction("ReviewList");
        }
    }
}

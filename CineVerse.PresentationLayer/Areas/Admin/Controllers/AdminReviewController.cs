using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class AdminReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public AdminReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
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
    }
}

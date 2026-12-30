using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._AdminLayoutNavbarComponentPartial
{
    public class _AdminLayoutNavbarComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _AdminLayoutNavbarComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IViewComponentResult Invoke()
        {
            var pending = _reviewService.TGetAllWithDetails()
                .Where(x => !x.ReviewIsApproved)
                .ToList();

            // Rozette toplam sayı, listede en yeni 5 yorum
            ViewBag.PendingCount = pending.Count;
            return View(pending.Take(5).ToList());
        }
    }
}

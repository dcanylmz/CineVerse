using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._AdminLayoutScriptComponentPartial
{
    public class _AdminLayoutScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminActorController : Controller
    {
        private readonly IActorService _actorService;

        public AdminActorController(IActorService actorService)
        {
            _actorService = actorService;
        }

        public IActionResult ActorList()
        {
            var values = _actorService.TGetAll();
            return View(values);
        }
        public IActionResult DeleteActor(int id)
        {
            var value = _actorService.TGetById(id);
            _actorService.TDelete(value);
            return View("ActorList");
        }
    }
}

using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AdminUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AdminUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult UserList()
        {
            var values = _appUserService.TGetAll();
            return View(values);
        }
        [HttpPost]
        public IActionResult ChangeStatus(int id)
        {
            _appUserService.TChangeStatus(id);
            return RedirectToAction("UserList");
        }
    }
}

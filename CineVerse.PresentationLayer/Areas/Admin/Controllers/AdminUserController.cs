using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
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

        public IActionResult ChangeStatus(int id)
        {
            _appUserService.TChangeStatus(id);
            return RedirectToAction("UserList");
        }
    }
}

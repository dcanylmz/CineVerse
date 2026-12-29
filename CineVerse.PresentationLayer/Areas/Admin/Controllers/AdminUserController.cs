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
        public IActionResult DeleteUser(int id)
        {
            var value = _appUserService.TGetById(id);

            try
            {
                _appUserService.TDelete(value);
            }
            catch (ValidationException ex)
            {
                TempData["Error"] = ex.Errors.First().ErrorMessage;
            }

            return RedirectToAction("UserList");
        }
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View(new Actor { ActorStatus = true });
        }
        [HttpPost]
        public IActionResult CreateUser(AppUser appUser)
        {
            try
            {
                _appUserService.TInsert(appUser);
                return RedirectToAction("UserList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(appUser);
            }

        }

        [HttpGet]
        public IActionResult UpdateActor(int id)
        {
            var value = _appUserService.TGetById(id);
            if (value == null)
            {
                return RedirectToAction("UserList");
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult UpdateActor(AppUser appUser)
        {
            try
            {
                _appUserService.TUpdate(appUser);
                return RedirectToAction("UserList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(appUser);
            }
        }
    }
}

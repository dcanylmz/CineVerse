using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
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
        [HttpPost]
        public async Task<IActionResult> FillPhotos()
        {
            try
            {
                var count = await _actorService.TFillPhotosAsync();
                TempData["Success"] = count > 0
                    ? $"{count} oyuncunun fotoğrafı eklendi."
                    : "Eklenecek yeni fotoğraf bulunamadı.";
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                TempData["Error"] = "TMDB anahtarı bulunamadı ya da geçersiz.";
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                TempData["Error"] = "TMDB'ye ulaşılamadı, lütfen tekrar dene.";
            }

            return RedirectToAction("ActorList");
        }

        public IActionResult DeleteActor(int id)
        {
            var value = _actorService.TGetById(id);

            try
            {
                _actorService.TDelete(value);
            }
            catch (ValidationException ex)
            {
                TempData["Error"] = ex.Errors.First().ErrorMessage;
            }

            return RedirectToAction("ActorList");
        }
        [HttpGet]
        public IActionResult CreateActor()
        {
            return View(new Actor { ActorStatus = true });
        }
        [HttpPost]
        public IActionResult CreateActor(Actor actor)
        {
            try
            {
                _actorService.TInsert(actor);
                return RedirectToAction("ActorList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(actor);
            }

        }

        [HttpGet]
        public IActionResult UpdateActor(int id)
        {
            var value = _actorService.TGetById(id);
            if (value == null)
            {
                return RedirectToAction("ActorList");
            }
            return View(value);
        }
        [HttpPost]
        public IActionResult UpdateActor(Actor actor)
        {
            try
            {
                _actorService.TUpdate(actor);
                return RedirectToAction("ActorList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(actor);
            }
        }
    }
}

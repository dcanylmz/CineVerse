using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineVerse.PresentationLayer.ViewComponents._ReviewFormComponentPartial
{
    public class _ReviewFormComponentPartial:ViewComponent
    {
        private readonly IAppUserService _appUserService;

        public _ReviewFormComponentPartial(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IViewComponentResult Invoke(int movieId)
        {
            ViewBag.Users = _appUserService.TGetListByFilter(x => x.Status)
                .Select(x => new SelectListItem
                {
                    Text = x.Name + " " + x.Surname,
                    Value = x.AppUserId.ToString()
                }).ToList();

            return View(new Review { MovieId = movieId });
        }
    }
}

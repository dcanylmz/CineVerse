using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace CineVerse.PresentationLayer.Controllers
{
    public class LanguageController : Controller
    {
        public IActionResult Change(string lang, string? returnUrl)
        {
            var language = lang == "en" ? "en" : "tr";
            var culture = new RequestCulture(CultureInfo.CurrentCulture, new CultureInfo(language));

            // Seçim bir yıl boyunca hatırlansın
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(culture),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true });

            // Sadece kendi sitemizdeki bir adrese geri dön
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
        }
    }
}

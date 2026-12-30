using CineVerse.BusinessLayer.Containers;
using CineVerse.PresentationLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddCineVerseServices();

// Admin girişi: giriş yapmayan kişi giriş sayfasına yönlendirilir
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

// Çoklu dil: çeviriler Resources klasöründe, seçilen dil cookie'de tutulur
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    // Sayı ve tarih biçimi değişmez, sadece arayüz metinleri değişir
    var formatCulture = CultureInfo.CurrentCulture;

    options.DefaultRequestCulture = new RequestCulture(formatCulture, new CultureInfo("tr"));
    options.SupportedCultures = [formatCulture];
    options.SupportedUICultures = [new CultureInfo("tr"), new CultureInfo("en")];
    options.RequestCultureProviders = [new CookieRequestCultureProvider()];
});

// Boş ya da hatalı alanlarda çıkan hazır mesajlar da seçilen dilde olsun
builder.Services.AddOptions<MvcOptions>().Configure<IStringLocalizerFactory>((options, factory) =>
{
    var localizer = factory.Create(typeof(SharedResource));
    var messages = options.ModelBindingMessageProvider;

    messages.SetValueMustNotBeNullAccessor(value => localizer["Bu alan boş geçilemez."]);
    messages.SetValueIsInvalidAccessor(value => localizer["Geçerli bir değer girin."]);
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => localizer["Geçerli bir değer girin."]);
});



var app = builder.Build();

app.Services.SeedCineVerseData();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=AdminDashboard}/{action=Index}/{id?}")
    .WithStaticAssets();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

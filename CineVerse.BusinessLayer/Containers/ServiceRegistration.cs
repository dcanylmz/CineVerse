using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Concrete;
using CineVerse.BusinessLayer.ValidationRules;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.DataAccessLayer.Seed;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CineVerse.BusinessLayer.Containers
{
    public static class ServiceRegistration
    {
        public static void AddCineVerseServices(this IServiceCollection services)
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            services.AddDbContext<CineverseContext>();

            services.AddHttpClient<IAiService, GeminiManager>();
            services.AddHttpClient<ITmdbService, TmdbManager>();
            services.AddScoped<IRecommendationService, RecommendationManager>();

            services.AddMemoryCache();
            services.AddScoped<IReviewAnalysisService, ReviewAnalysisManager>();

            services.AddScoped<IActorDal, EfActorDal>();
            services.AddScoped<IActorService, ActorManager>();

            services.AddScoped<IGenreDal, EfGenreDal>();
            services.AddScoped<IGenreService, GenreManager>();

            services.AddScoped<IMovieDal, EfMovieDal>();
            services.AddScoped<IMovieService, MovieManager>();

            services.AddScoped<IReviewDal, EfReviewDal>();
            services.AddScoped<IReviewService, ReviewManager>();

            services.AddScoped<IMovieActorDal, EfMovieActorDal>();
            services.AddScoped<IMovieActorService, MovieActorManager>();

            services.AddScoped<IAppUserDal, EfAppUserDal>();
            services.AddScoped<IAppUserService, AppUserManager>();

            services.AddScoped<IDashboardDal, EfDashboardDal>();
            services.AddScoped<IDashboardService, DashboardManager>();

            services.AddScoped<IReportService, ReportManager>();

            services.AddScoped<IValidator<Genre>, CategoryValidator>();
            services.AddScoped<IValidator<Movie>, MovieValidator>();
            services.AddScoped<IValidator<Actor>, ActorValidator>();
            services.AddScoped<IValidator<MovieActor>, MovieActorValidator>();
            services.AddScoped<IValidator<Review>, ReviewValidator>();
        }

        public static void SeedCineVerseData(this IServiceProvider provider)
        {
            using var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CineverseContext>();
            DataSeeder.Seed(context);
        }
    }
}

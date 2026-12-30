using CineVerse.DataAccessLayer.Context;
using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Seed
{
    public static class DataSeeder
    {
        public static void Seed(CineverseContext context)
        {
            SeedGenres(context);
            SeedActors(context);
            SeedMovies(context);
            SeedCovers(context);
            SeedTrailers(context);
            SeedDescriptions(context);
            SeedCast(context);
            SeedUsers(context);
            SeedReviews(context);

        }

        private static void SeedGenres(CineverseContext context)
        {
            var genres = new List<Genre>
            {
                new() { GenreTitle = "Aksiyon", GenreIcon = "bi bi-lightning-charge" },
                new() { GenreTitle = "Bilim Kurgu", GenreIcon = "bi bi-rocket-takeoff" },
                new() { GenreTitle = "Komedi", GenreIcon = "bi bi-emoji-laughing" },
                new() { GenreTitle = "Romantik", GenreIcon = "bi bi-heart" },
                new() { GenreTitle = "Korku", GenreIcon = "bi bi-moon-stars" },
                new() { GenreTitle = "Gerilim", GenreIcon = "bi bi-search" },
                new() { GenreTitle = "Macera", GenreIcon = "bi bi-compass" },
                new() { GenreTitle = "Fantastik", GenreIcon = "bi bi-magic" },
                new() { GenreTitle = "Animasyon", GenreIcon = "bi bi-palette" },
                new() { GenreTitle = "Dram", GenreIcon = "bi bi-mask" },

            };

            foreach (var genre in genres)
            {
                if (!context.Genres.Any(x => x.GenreTitle == genre.GenreTitle))
                {
                    context.Genres.Add(genre);
                }
            }

            context.SaveChanges();
        }

        private static void SeedActors(CineverseContext context)
        {
            var actors = ActorSeedData.GetActors();

            foreach (var actor in actors)
            {
                if (!context.Actors.Any(x => x.ActorName == actor.ActorName && x.ActorSurname == actor.ActorSurname))
                {
                    context.Actors.Add(actor);
                }
            }

            context.SaveChanges();
        }

        private static void SeedMovies(CineverseContext context)
        {
            foreach (var item in MovieSeedData.GetMovies())
            {
                if (context.Movies.Any(x => x.MovieTitle == item.Movie.MovieTitle))
                {
                    continue;
                }

                var genre = context.Genres.First(x => x.GenreTitle == item.GenreTitle);
                item.Movie.GenreId = genre.GenreId;
                context.Movies.Add(item.Movie);
            }

            context.SaveChanges();
        }
        private static void SeedCast(CineverseContext context)
        {
            foreach (var item in CastSeedData.GetCast())
            {
                var movie = context.Movies.FirstOrDefault(x => x.MovieTitle == item.MovieTitle);
                var actor = context.Actors.FirstOrDefault(x => x.ActorName == item.ActorName && x.ActorSurname == item.ActorSurname);

                if (movie == null || actor == null)
                {
                    continue;
                }

                if (context.MovieActors.Any(x => x.MovieId == movie.MovieId && x.ActorId == actor.ActorId))
                {
                    continue;
                }

                context.MovieActors.Add(new MovieActor
                {
                    MovieId = movie.MovieId,
                    ActorId = actor.ActorId,
                    CharacterName = item.CharacterName,
                    CastOrder = item.CastOrder,
                    IsLeadingRole = item.IsLeadingRole
                });
            }

            context.SaveChanges();
        }

        private static void SeedUsers(CineverseContext context)
        {
            foreach (var user in ReviewSeedData.GetUsers())
            {
                if (!context.AppUsers.Any(x => x.Email == user.Email))
                {
                    context.AppUsers.Add(user);
                }
            }

            context.SaveChanges();
        }

        private static void SeedReviews(CineverseContext context)
        {
            foreach (var item in ReviewSeedData.GetReviews())
            {
                var movie = context.Movies.FirstOrDefault(x => x.MovieTitle == item.MovieTitle);
                var user = context.AppUsers.FirstOrDefault(x => x.Email == item.UserEmail);
                
                // İkisinden biri yoksa bu yorumu atla
                if (movie == null || user == null)
                {
                    continue;
                }

                // Bu kullanıcı bu filme zaten yorum yazdıysa atla
                if (context.Reviews.Any(x => x.MovieId == movie.MovieId && x.AppUserId == user.AppUserId))
                {
                    continue;
                }

                context.Reviews.Add(new Review
                {
                    MovieId = movie.MovieId,
                    AppUserId = user.AppUserId,
                    ReviewTitle = item.Title,
                    ReviewComment = item.Comment,
                    ReviewRating = item.Rating,
                    ReviewDate = DateTime.Now.AddDays(-item.DaysAgo),
                    ReviewIsApproved = item.IsApproved,
                    ReviewContainsSpoiler = item.ContainsSpoiler,
                    ReviewStatus = true
                });
            }

            context.SaveChanges();
        }
        private static void SeedCovers(CineverseContext context)
        {
            var covers = new Dictionary<string, string>
            {
                ["Esaretin Bedeli"] = "https://image.tmdb.org/t/p/w1280/kXfqcdQKsToO0OUXHcrrNCHDBzO.jpg",
                ["Kara Şövalye"] = "https://image.tmdb.org/t/p/w1280/nMKdUUepR0i5zn0y1T4CsSB5chy.jpg",
                ["Başlangıç"] = "https://image.tmdb.org/t/p/w1280/s3TBrRGB1iav7gFOCNx3H31MoES.jpg",
                ["Yıldızlararası"] = "https://image.tmdb.org/t/p/w1280/xJHokMbljvjADYdit5fK5VQsXEG.jpg"
            };

            foreach (var cover in covers)
            {
                var movie = context.Movies.FirstOrDefault(x => x.MovieTitle == cover.Key);

                if (movie != null && string.IsNullOrEmpty(movie.MovieCoverImageUrl))
                {
                    movie.MovieCoverImageUrl = cover.Value;
                }
            }

            context.SaveChanges();
        }
        // Filmlerin İngilizce açıklamaları; sadece boş olanlar doldurulur
        private static void SeedDescriptions(CineverseContext context)
        {
            var descriptions = DescriptionSeedData.GetDescriptions();

            foreach (var description in descriptions)
            {
                var movie = context.Movies.FirstOrDefault(x => x.MovieTitle == description.Key);

                if (movie != null && string.IsNullOrEmpty(movie.MovieDescriptionEn))
                {
                    movie.MovieDescriptionEn = description.Value;
                }
            }

            context.SaveChanges();
        }

        private static void SeedTrailers(CineverseContext context)
        {
            var trailers = new Dictionary<string, string>
            {
                ["Başlangıç"] = "https://www.youtube.com/watch?v=YoHD9XEInc0",
                ["Yıldızlararası"] = "https://www.youtube.com/watch?v=zSWdZVtXT7E",
                ["Kara Şövalye"] = "https://www.youtube.com/watch?v=EXeTwQWrcwY",
                ["Esaretin Bedeli"] = "https://www.youtube.com/watch?v=PLl99DlL6b4",
                ["Matrix"] = "https://www.youtube.com/watch?v=vKQi3bBA1y8"
            };

            foreach (var trailer in trailers)
            {
                var movie = context.Movies.FirstOrDefault(x => x.MovieTitle == trailer.Key);

                if (movie != null && string.IsNullOrEmpty(movie.MovieTrailerUrl))
                {
                    movie.MovieTrailerUrl = trailer.Value;
                }
            }

            context.SaveChanges();
        }

    }
}
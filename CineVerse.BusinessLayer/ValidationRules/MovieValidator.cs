using CineVerse.BusinessLayer.Messages;
using CineVerse.EntityLayer.Entities;
using FluentValidation;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class MovieValidator : AbstractValidator<Movie>
    {
        public MovieValidator()
        {
            RuleFor(x => x.MovieTitle)
                .NotEmpty().WithMessage(MovieMessages.TitleRequired)
                .MaximumLength(150).WithMessage(MovieMessages.TitleMaxLength);

            RuleFor(x => x.MovieDescription)
                .NotEmpty().WithMessage(MovieMessages.DescriptionRequired);

            RuleFor(x => x.MoviePosterUrl)
                .NotEmpty().WithMessage(MovieMessages.PosterRequired);

            RuleFor(x => x.GenreId)
                .NotNull().WithMessage(MovieMessages.GenreRequired);

            RuleFor(x => x.MovieReleaseDate)
                .NotEmpty().WithMessage(MovieMessages.ReleaseDateRequired);

            RuleFor(x => x.MovieDuration)
                .InclusiveBetween(1, 600).WithMessage(MovieMessages.DurationRange);

            RuleFor(x => x.MovieImdbRating)
                .InclusiveBetween(0, 10).WithMessage(MovieMessages.ImdbRange);
        }
    }
}
using CineVerse.BusinessLayer.Messages;
using CineVerse.EntityLayer.Entities;
using FluentValidation;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class MovieActorValidator : AbstractValidator<MovieActor>
    {
        public MovieActorValidator()
        {
            RuleFor(x => x.ActorId)
                .GreaterThan(0).WithMessage(MovieActorMessages.ActorRequired);
            RuleFor(x => x.CharacterName)
                .NotEmpty().WithMessage(MovieActorMessages.CharacterRequired);
            RuleFor(x => x.CharacterName)
                .MaximumLength(100).WithMessage(MovieActorMessages.CharacterMaxLength);
            RuleFor(x => x.CastOrder)
                .GreaterThan(0).WithMessage(MovieActorMessages.CastOrderInvalid);
        }
    }
}
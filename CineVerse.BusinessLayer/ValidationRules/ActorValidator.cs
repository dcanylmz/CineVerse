using CineVerse.BusinessLayer.Messages;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class ActorValidator : AbstractValidator<Actor>
    {
        public ActorValidator()
        {
            RuleFor(x => x.ActorName)
                .NotEmpty().WithMessage(ActorMessages.NameRequired)
                .Length(2, 50).WithMessage(ActorMessages.NameLength);

            RuleFor(x => x.ActorBirthDate)
                .LessThanOrEqualTo(DateTime.Today).WithMessage(ActorMessages.BirthDateInvalid);

            RuleFor(x => x.ActorImageUrl)
                .Must(x => Uri.TryCreate(x, UriKind.Absolute, out _))
                .When(x => !string.IsNullOrWhiteSpace(x.ActorImageUrl))
                .WithMessage(ActorMessages.ImageInvalid);

            RuleFor(x => x.ActorSurname)
                .NotEmpty().WithMessage(ActorMessages.SurnameRequired)
                .MaximumLength(50).WithMessage(ActorMessages.SurnameMaxLength);

            RuleFor(x => x.ActorBirthPlace)
                .NotEmpty().WithMessage(ActorMessages.BirthPlaceRequired);

            RuleFor(x => x.ActorNationality)
                .NotEmpty().WithMessage(ActorMessages.NationalityRequired);

            RuleFor(x => x.ActorBiography)
                .MaximumLength(2000).WithMessage(ActorMessages.BiographyMaxLength);


        }
    }
}

using CineVerse.BusinessLayer.Messages;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class ReviewValidator : AbstractValidator<Review>
    {
        public ReviewValidator()
        {
            RuleFor(x => x.ReviewTitle)
                .NotEmpty().WithMessage(ReviewMessages.TitleRequired)
                .Length(5, 100).WithMessage(ReviewMessages.TitleLength);
            RuleFor(x => x.ReviewComment)
                .NotEmpty().WithMessage(ReviewMessages.CommentRequired)
                .Length(20, 2000).WithMessage(ReviewMessages.CommentLength);
            RuleFor(x => x.ReviewRating)
                .InclusiveBetween(0, 10).WithMessage(ReviewMessages.RatingRange);
            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage(ReviewMessages.MovieRequired);
            RuleFor(x => x.AppUserId)
                .GreaterThan(0).WithMessage(ReviewMessages.UserRequired);




        }
    }
}

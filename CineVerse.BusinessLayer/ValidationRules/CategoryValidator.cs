using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.ValidationRules
{
    public class CategoryValidator : AbstractValidator<Genre>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.GenreTitle).NotEmpty().WithMessage("Basligi bos gecemezsiniz!");
            RuleFor(x => x.GenreTitle).MinimumLength(3).WithMessage("Lutfen en az 3 karakter veri girisi yapiniz!");
            RuleFor(x => x.GenreTitle).MaximumLength(30).WithMessage("Lutfen en fazla 30 karakter veri girisi yapiniz!");
            RuleFor(x => x.GenreIcon).NotEmpty().WithMessage("Ikon bos gecilemez!");
        }
    }
}

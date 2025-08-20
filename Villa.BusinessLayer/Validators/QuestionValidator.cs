using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Villa.EntityLayer.Entities;

namespace Villa.BusinessLayer.Validators
{
    public class QuestionValidator:AbstractValidator<Quest>
    {

        public QuestionValidator()
        {
            RuleFor(x=>x.Question).NotEmpty().WithMessage("Soru Boş Bırakılamaz.");
            RuleFor(x=>x.Question).MinimumLength(10).WithMessage("Minimum 10 karakterli bir soru giriniz.");
            RuleFor(x=>x.Question).MaximumLength(200).WithMessage("Maksimum 200 karakterli bir soru giriniz.");
            RuleFor(x=>x.Answer).NotEmpty().WithMessage("Cevap Boş Bırakılamaz.");
            RuleFor(x => x.Answer).MinimumLength(10).WithMessage("Minimum 10 karakterli bir cevap giriniz.");
            RuleFor(x => x.Answer).MaximumLength(200).WithMessage("Maksimum 200 karakterli bir cevap giriniz.");
        }
    }
}

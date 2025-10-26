using Common.Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Forms.Validators
{
    public class ComponentValidator : AbstractValidator<Komponenta>
    {
        public ComponentValidator() 
        {
            RuleFor(k => k.Opis)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!");
        }
    }
}

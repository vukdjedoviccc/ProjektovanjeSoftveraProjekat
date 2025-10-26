using Common.Domain;
using FluentValidation;

namespace Client.Forms.Validators
{
    public class ComputerValidator : AbstractValidator<Racunar>
    {
        public ComputerValidator()
        {
            RuleFor(r => r.NazivRacunara)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!");
            RuleFor(r => r.Opis)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!");
            RuleFor(r => r.Cena)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!")
                .GreaterThan(0).WithMessage("{PropertyName} mora biti pozitivan broj!");
        }
    }
}

using Common.Domain;
using FluentValidation;
using System.Linq;

namespace Client.Forms.Validators
{
    public class ClientValidator : AbstractValidator<Klijent>
    {
        public ClientValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleFor(k => k.PIB)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!")
                .Length(8).WithMessage("{PropertyName} mora da sadrži 8 cifara! Pokušajte ponovo!")
                .Must(ValidPIB).WithMessage("{PropertyName} mora da sadrži samo brojeve!");
            RuleFor(k => k.NazivKlijenta)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!");
            RuleFor(k => k.Email)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!")
                .EmailAddress().WithMessage("{PropertyName} mora da bude email adresa");
            RuleFor(k => k.BrojTelefona)
                .NotEmpty().WithMessage("Niste uneli podatke za {PropertyName}! Pokušajte ponovo!")
                .Matches("^(\\+3816[0-9]{7,8})$").WithMessage("{PropertyName} mora biti unet kao validan broj telefona u formatu +381! Pokušajte ponovo!");
        }

        private bool ValidPIB(string pib)
        {
            return pib.All(char.IsDigit);
        }
    }
}

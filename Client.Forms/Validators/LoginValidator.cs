using FluentValidation;

namespace Client.Forms.Validators
{
    public class LoginValidator : AbstractValidator<FrmLogin>
    {
        public LoginValidator()
        {
            RuleFor(f => f.TxtUsername.Text)
                .NotEmpty().WithMessage("Niste uneli podatke za Username! Pokušajte ponovo!");
            RuleFor(f => f.TxtPassword.Text)
                .NotEmpty().WithMessage("Niste uneli podatke za Password! Pokušajte ponovo!");
        }
    }
}

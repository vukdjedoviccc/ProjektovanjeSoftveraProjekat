using Common.Domain;
using FluentValidation;
using System;

namespace Client.Forms.Validators
{
    public class BillValidator : AbstractValidator<Racun>
    {
        public BillValidator()
        {
            RuleFor(r => r.DatumIVreme)
                .GreaterThanOrEqualTo(DateTime.Now).WithMessage("Datum i vreme ne mogu biti u prošlosti!");
        }
    }
}

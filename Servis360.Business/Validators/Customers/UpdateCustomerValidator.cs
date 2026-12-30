using FluentValidation;
using Servis360.Business.Dtos.CustomerDtos;

namespace Servis360.Business.Validators.Customers;

public sealed class UpdateCustomerValidator: AbstractValidator<UpdateCustomerDto>
{
    public UpdateCustomerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Müşteri adı zorunludur.").MaximumLength(150).WithMessage("Müşteri adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.PhoneNumber).MaximumLength(20).WithMessage("Telefon numarası en fazla 20 karakter olabilir.");

        When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
        {
            RuleFor(x => x.Email).EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.").MaximumLength(256).WithMessage("E-posta adresi en fazla 256 karakter olabilir.");
        });

        RuleFor(x => x.Address).MaximumLength(500);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.District).MaximumLength(100);
    }
}
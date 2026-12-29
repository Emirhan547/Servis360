using FluentValidation;
using Servis360.Business.Dtos.OrganizationDtos;

namespace Servis360.Business.Validators.Organizations;

public sealed class UpdateOrganizationValidator: AbstractValidator<UpdateOrganizationDto>
{
    public UpdateOrganizationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Organizasyon adı zorunludur.").MaximumLength(150).WithMessage("Organizasyon adı en fazla 150 karakter olabilir.");
        RuleFor(x => x.TaxNumber).NotEmpty().WithMessage("Vergi numarası zorunludur.").MaximumLength(20).WithMessage("Vergi numarası en fazla 20 karakter olabilir.");
        RuleFor(x => x.PhoneNumber).MaximumLength(20).WithMessage("Telefon numarası en fazla 20 karakter olabilir.");
        When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
        {
            RuleFor(x => x.Email).EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
        });
        RuleFor(x => x.Address).MaximumLength(500);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.District).MaximumLength(100);
    }
}
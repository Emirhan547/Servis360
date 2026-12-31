using FluentValidation;
using Servis360.Business.Dtos.ServiceRequestDtos;

namespace Servis360.Business.Validators.ServiceRequests;

public sealed class CreateServiceRequestValidator
    : AbstractValidator<CreateServiceRequestDto>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Servis talebi başlığı zorunludur.").MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olabilir.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Servis talebi açıklaması zorunludur.").MaximumLength(3000).WithMessage("Açıklama en fazla 3000 karakter olabilir.");
        RuleFor(x => x.Priority).IsInEnum().WithMessage("Geçerli bir öncelik seviyesi seçiniz.");
        RuleFor(x => x.ServiceAddress).MaximumLength(500);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.District).MaximumLength(100);
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("Müşteri seçimi zorunludur.");
        RuleFor(x => x.ServiceCategoryId).NotEmpty().WithMessage("Hizmet kategorisi seçimi zorunludur.");
    }
}
using FluentValidation;
using Servis360.Business.Dtos.ServiceRequestDtos;

namespace Servis360.Business.Validators.ServiceRequests;

public sealed class ChangeServiceRequestStatusValidator : AbstractValidator<ChangeServiceRequestStatusDto>
{
    public ChangeServiceRequestStatusValidator()
    {
        RuleFor(x => x.NewStatus)
            .IsInEnum()
            .WithMessage("Geçerli bir servis talebi durumu seçiniz.");

        RuleFor(x => x.Note)
            .MaximumLength(1000)
            .WithMessage("Açıklama en fazla 1000 karakter olabilir.");
    }
}
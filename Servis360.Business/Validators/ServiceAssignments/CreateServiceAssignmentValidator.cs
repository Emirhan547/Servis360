using FluentValidation;
using Servis360.Business.Dtos.ServiceAssignmentDtos;

namespace Servis360.Business.Validators.ServiceAssignments;

public sealed class CreateServiceAssignmentValidator
    : AbstractValidator<CreateServiceAssignmentDto>
{
    public CreateServiceAssignmentValidator()
    {
        RuleFor(x => x.TechnicianProfileId)
            .NotEmpty()
            .WithMessage("Teknisyen seçimi zorunludur.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Atama açıklaması en fazla 1000 karakter olabilir.");
    }
}
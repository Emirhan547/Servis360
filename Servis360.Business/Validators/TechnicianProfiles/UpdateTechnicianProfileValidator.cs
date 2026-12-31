using FluentValidation;
using Servis360.Business.Dtos.TechnicianProfileDtos;

namespace Servis360.Business.Validators.TechnicianProfiles;

public sealed class UpdateTechnicianProfileValidator
    : AbstractValidator<UpdateTechnicianProfileDto>
{
    public UpdateTechnicianProfileValidator()
    {
        RuleFor(x => x.EmployeeNumber)
            .MaximumLength(50)
            .WithMessage("Personel numarası en fazla 50 karakter olabilir.");

        RuleFor(x => x.Specialization)
            .MaximumLength(150)
            .WithMessage("Uzmanlık alanı en fazla 150 karakter olabilir.");
    }
}
using FluentValidation;
using Servis360.Business.Dtos.AppointmentDtos;

namespace Servis360.Business.Validators.Appointments;

public sealed class RescheduleAppointmentValidator
    : AbstractValidator<RescheduleAppointmentDto>
{
    public RescheduleAppointmentValidator()
    {
        RuleFor(x => x.StartsAt)
            .Must(x => x > DateTimeOffset.Now)
            .WithMessage("Yeni randevu başlangıç tarihi gelecekte olmalıdır.");

        RuleFor(x => x.EndsAt)
            .GreaterThan(x => x.StartsAt)
            .WithMessage("Randevu bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Randevu notu en fazla 1000 karakter olabilir.");
    }
}
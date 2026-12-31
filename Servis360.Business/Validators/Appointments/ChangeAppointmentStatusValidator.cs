using FluentValidation;
using Servis360.Business.Dtos.AppointmentDtos;

namespace Servis360.Business.Validators.Appointments;

public sealed class ChangeAppointmentStatusValidator: AbstractValidator<ChangeAppointmentStatusDto>
{
    public ChangeAppointmentStatusValidator()
    {
        RuleFor(x => x.NewStatus).IsInEnum().WithMessage("Geçerli bir randevu durumu seçiniz.");
    }
}
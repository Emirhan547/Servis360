using FluentValidation;
using Servis360.Business.Dtos.ServiceCommentDtos;

namespace Servis360.Business.Validators.ServiceComments;

public sealed class CreateServiceCommentValidator
    : AbstractValidator<CreateServiceCommentDto>
{
    public CreateServiceCommentValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Yorum içeriği zorunludur.")
            .MaximumLength(3000)
            .WithMessage("Yorum en fazla 3000 karakter olabilir.");
    }
}
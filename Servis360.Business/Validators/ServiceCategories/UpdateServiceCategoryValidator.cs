using FluentValidation;
using Servis360.Business.Dtos.ServiceCategoryDtos;

namespace Servis360.Business.Validators.ServiceCategories;

public sealed class UpdateServiceCategoryValidator
    : AbstractValidator<UpdateServiceCategoryDto>
{
    public UpdateServiceCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Kategori adı zorunludur.")
            .MaximumLength(100)
            .WithMessage("Kategori adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Açıklama en fazla 500 karakter olabilir.");
    }
}
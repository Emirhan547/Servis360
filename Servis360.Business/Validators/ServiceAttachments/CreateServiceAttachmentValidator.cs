using FluentValidation;
using Servis360.Business.Dtos.ServiceAttachmentDtos;

namespace Servis360.Business.Validators.ServiceAttachments;

public sealed class CreateServiceAttachmentValidator
    : AbstractValidator<CreateServiceAttachmentDto>
{
    private static readonly string[] AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "application/pdf"
    ];

    public CreateServiceAttachmentValidator()
    {
        RuleFor(x => x.OriginalFileName)
            .NotEmpty()
            .WithMessage("Dosya adı zorunludur.")
            .MaximumLength(255)
            .WithMessage("Dosya adı en fazla 255 karakter olabilir.");

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .WithMessage("Dosya türü zorunludur.")
            .Must(x => AllowedContentTypes.Contains(x.ToLowerInvariant()))
            .WithMessage("Yalnızca JPEG, PNG, WEBP ve PDF dosyaları yüklenebilir.");

        RuleFor(x => x.FileSizeBytes)
            .GreaterThan(0)
            .WithMessage("Dosya boş olamaz.")
            .LessThanOrEqualTo(10 * 1024 * 1024)
            .WithMessage("Dosya boyutu en fazla 10 MB olabilir.");
    }
}
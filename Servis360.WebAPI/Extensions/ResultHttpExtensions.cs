using Servis360.Business.Results;

namespace Servis360.WebAPI.Extensions;

public static class ResultHttpExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccessful)
            return Results.Ok(result.Data);

        return result.FailureType switch
        {
            ResultFailureType.NotFound =>
                Results.Problem(
                    title: "Kayıt bulunamadı.",
                    detail: result.ErrorMessage,
                    statusCode: StatusCodes.Status404NotFound),

            ResultFailureType.Conflict =>
                Results.Problem(
                    title: "İşlem çakışması.",
                    detail: result.ErrorMessage,
                    statusCode: StatusCodes.Status409Conflict),

            ResultFailureType.Unauthorized =>
                Results.Problem(
                    title: "Kimlik doğrulama gerekli.",
                    detail: result.ErrorMessage,
                    statusCode: StatusCodes.Status401Unauthorized),

            ResultFailureType.Forbidden =>
                Results.Problem(
                    title: "Erişim reddedildi.",
                    detail: result.ErrorMessage,
                    statusCode: StatusCodes.Status403Forbidden),

            _ => Results.Problem(
                title: "İşlem gerçekleştirilemedi.",
                detail: result.ErrorMessage,
                statusCode: StatusCodes.Status400BadRequest)
        };
    }
}

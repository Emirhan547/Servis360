namespace Servis360.Business.Results;

public sealed class Result<T>
{
    public T? Data { get; }

    public bool IsSuccessful => FailureType == ResultFailureType.None;

    public bool IsFailure => !IsSuccessful;

    public ResultFailureType FailureType { get; }

    public string? ErrorMessage { get; }

    private Result(T? data,ResultFailureType failureType,string? errorMessage)
    {
        Data = data;
        FailureType = failureType;
        ErrorMessage = errorMessage;
    }

    public static Result<T> Success(T? data) => new(data, ResultFailureType.None, null);

    public static Result<T> Success()=> new(default, ResultFailureType.None, null);

    public static Result<T> Fail(string errorMessage)=> CreateFailure(ResultFailureType.Failure, errorMessage);

    public static Result<T> NotFound(string errorMessage)=> CreateFailure(ResultFailureType.NotFound, errorMessage);

    public static Result<T> Conflict(string errorMessage)=> CreateFailure(ResultFailureType.Conflict, errorMessage);

    private static Result<T> CreateFailure(ResultFailureType failureType,string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new Result<T>(default, failureType, errorMessage);
    }
    public static Result<T> Unauthorized(string errorMessage)
    => CreateFailure(ResultFailureType.Unauthorized, errorMessage);

    public static Result<T> Forbidden(string errorMessage)
        => CreateFailure(ResultFailureType.Forbidden, errorMessage);
}
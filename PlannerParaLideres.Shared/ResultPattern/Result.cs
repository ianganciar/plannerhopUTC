using System.Net;

namespace PlannerParaLideres.Shared.ResultPattern;
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; } = string.Empty;
    public HttpStatusCode StatusCode { get; }
    public List<string> ErrorDetails { get; } = new();

    protected Result(
        bool isSuccess,
        string error = "",
        HttpStatusCode statusCode = HttpStatusCode.OK,
        List<string>? errorDetails = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        StatusCode = statusCode;
        ErrorDetails = errorDetails ?? new List<string>();
    }

    public static Result Success(
        HttpStatusCode statusCode = HttpStatusCode.OK)
        => new Result(true, string.Empty, statusCode);

    public static Result Failure(
        string error,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest,
        List<string>? errorDetails = null)
        => new Result(false, error, statusCode, errorDetails);

    public static Result<T> Success<T>(
        T value,
        HttpStatusCode statusCode = HttpStatusCode.OK)
        => Result<T>.Success(value, statusCode);

    public static Result<T> Failure<T>(
        string error,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest,
        List<string>? errorDetails = null)
        => Result<T>.Failure(error, statusCode, errorDetails);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(
        T? value,
        bool isSuccess,
        string error = "",
        HttpStatusCode statusCode = HttpStatusCode.OK,
        List<string>? errorDetails = null)
        : base(isSuccess, error, statusCode, errorDetails)
    {
        Value = value;
    }

    public static Result<T> Success(
        T value,
        HttpStatusCode statusCode = HttpStatusCode.OK)
        => new Result<T>(
            value,
            true,
            string.Empty,
            statusCode
        );

    public static new Result<T> Failure(
        string error,
        HttpStatusCode statusCode = HttpStatusCode.BadRequest,
        List<string>? errorDetails = null)
        => new Result<T>(
            default,
            false,
            error,
            statusCode,
            errorDetails
        );

    public Result<TNew> Map<TNew>(Func<T, TNew> mapFunc)
    {
        if (IsFailure)
            return Result.Failure<TNew>(Error, StatusCode, ErrorDetails);

        return Value is null
            ? Result.Failure<TNew>("Value is null")
            : Result.Success(mapFunc(Value), StatusCode);
    }

    public Result<T> OnSuccess(Action<T> action)
    {
        if (IsSuccess && Value is not null)
            action(Value);
        return this;
    }

    public Result<T> OnFailure(Action<string, List<string>> action)
    {
        if (IsFailure)
            action(Error, ErrorDetails);
        return this;
    }
}
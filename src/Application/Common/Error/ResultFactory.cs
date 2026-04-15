namespace Application.Common.Error;

/// <summary>
/// Convenience factory methods for creating Result instances.
/// </summary>
public static class ResultFactory
{
    public static Result Ok() => Result.Success();
    public static Result<T> Ok<T>(T value) => Result<T>.Success(value);

    public static Result Fail(Error error) => Result.Failure(error);
    public static Result<T> Fail<T>(Error error) => Result<T>.Failure(error);

    public static Result ValidationError(string code, string description) =>
        Result.Failure(Error.Validation(code, description));

    public static Result NotFoundError(string code, string description) =>
        Result.Failure(Error.NotFound(code, description));
}

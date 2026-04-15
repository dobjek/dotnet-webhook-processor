namespace Application.Common.Error;

/// <summary>
/// Represents a typed error with a code and human-readable description.
/// Maps to ProblemDetails at the API boundary.
/// </summary>
public sealed record Error(ErrorType Type, string Code, string Description)
{
    public static Error Validation(string code, string description) =>
        new(ErrorType.Validation, code, description);

    public static Error NotFound(string code, string description) =>
        new(ErrorType.NotFound, code, description);

    public static Error Conflict(string code, string description) =>
        new(ErrorType.Conflict, code, description);

    public static Error Unauthorized(string code, string description) =>
        new(ErrorType.Unauthorized, code, description);

    public static Error InternalError(string description) =>
        new(ErrorType.InternalError, "InternalError", description);
}

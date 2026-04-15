namespace Application.Common.Error;

/// <summary>
/// Categorizes errors for consistent HTTP status code mapping.
/// </summary>
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    InternalError
}

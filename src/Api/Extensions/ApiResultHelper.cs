using Application.Common.Error;
using Microsoft.AspNetCore.Http;

namespace Api.Extensions;

/// <summary>
/// Maps Result objects to appropriate HTTP responses using ProblemDetails.
/// Error detail visibility is controlled by environment: full details on
/// Development, generic messages on Staging/Production.
/// </summary>
public static class ApiResultHelper
{
    private static bool _allowFullErrorDetails;

    /// <summary>
    /// Call once at startup to configure error detail visibility.
    /// </summary>
    public static void Configure(IHostEnvironment environment)
    {
        _allowFullErrorDetails = environment.IsDevelopment();
    }

    /// <summary>
    /// Converts a Result to an IResult HTTP response.
    /// Success returns 200 OK. Failure returns a ProblemDetails response.
    /// </summary>
    public static IResult ToResponse(Result result)
    {
        if (result.IsSuccess)
            return Results.Ok();

        return ToProblemDetails(result.Error!);
    }

    /// <summary>
    /// Converts a Result&lt;T&gt; to an IResult HTTP response.
    /// Success returns 200 OK with the value. Failure returns a ProblemDetails response.
    /// </summary>
    public static IResult ToResponse<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        return ToProblemDetails(result.Error!);
    }

    private static IResult ToProblemDetails(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.InternalError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        var detail = _allowFullErrorDetails
            ? error.Description
            : error.Type == ErrorType.InternalError
                ? "An internal error occurred."
                : error.Description;

        return Results.Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: detail);
    }
}

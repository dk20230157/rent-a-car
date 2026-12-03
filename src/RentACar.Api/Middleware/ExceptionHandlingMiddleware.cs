using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Common.Exceptions;

namespace RentACar.Api.Middleware;

/// <summary>
/// Pretvara izuzetke iz Application sloja u HTTP odgovore u formatu ProblemDetails (RFC 9457):
/// <list type="bullet">
/// <item><see cref="ValidationException"/> (FluentValidation) → 400 sa listom grešaka po poljima</item>
/// <item><see cref="NotFoundException"/> → 404</item>
/// <item><see cref="ConflictException"/> → 409</item>
/// <item><see cref="UnauthorizedException"/> (neuspešna prijava) → 401</item>
/// <item>sve ostalo → 500, bez detalja greške u odgovoru (detalji idu samo u log)</item>
/// </list>
/// Kontroleri i handleri zato ne hvataju izuzetke i ne biraju statusne kodove za greške.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var problem = ToProblemDetails(exception);

            if (problem.Status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Neobrađena greška za {Method} {Path}", context.Request.Method, context.Request.Path);
            }

            problem.Instance = context.Request.Path;
            problem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = problem.Status!.Value;
            await context.Response.WriteAsJsonAsync(
                problem, problem.GetType(), options: null, contentType: "application/problem+json");
        }
    }

    private static ProblemDetails ToProblemDetails(Exception exception) => exception switch
    {
        ValidationException validation => new ValidationProblemDetails(GroupErrors(validation))
        {
            Status = StatusCodes.Status400BadRequest,
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Title = "Zahtev nije ispravan.",
        },
        NotFoundException => new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
            Title = "Nije pronađeno.",
            Detail = exception.Message,
        },
        ConflictException => new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
            Title = "Konflikt sa postojećim podacima.",
            Detail = exception.Message,
        },
        UnauthorizedException => new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.2",
            Title = "Prijava nije uspela.",
            Detail = exception.Message,
        },
        _ => new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
            Title = "Došlo je do neočekivane greške.",
        },
    };

    /// <summary>
    /// Greške grupisane po polju, sa imenom polja kao u JSON-u (camelCase), npr. "oprema[0].kolicina".
    /// </summary>
    private static Dictionary<string, string[]> GroupErrors(ValidationException exception) =>
        exception.Errors
            .GroupBy(e => ToJsonPath(e.PropertyName))
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

    private static string ToJsonPath(string propertyPath) =>
        string.Join('.', propertyPath
            .Split('.')
            .Select(segment => segment.Length == 0 ? segment : char.ToLowerInvariant(segment[0]) + segment[1..]));
}

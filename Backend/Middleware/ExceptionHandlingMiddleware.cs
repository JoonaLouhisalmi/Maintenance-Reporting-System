using Microsoft.AspNetCore.Mvc;

namespace Backend.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException exception)
        {
            _logger.LogWarning(
                exception,
                "Invalid request."
            );

            await WriteProblemAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Virheellinen pyyntö",
                exception.Message
            );
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(
                exception,
                "Unauthorized request."
            );

            await WriteProblemAsync(
                context,
                StatusCodes.Status401Unauthorized,
                "Kirjautuminen vaaditaan",
                exception.Message
            );
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogWarning(
                exception,
                "Operation could not be completed."
            );

            await WriteProblemAsync(
                context,
                StatusCodes.Status409Conflict,
                "Toimintoa ei voitu suorittaa",
                exception.Message
            );
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled server error."
            );

            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Palvelinvirhe",
                "Palvelimella tapahtui odottamaton virhe."
            );
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail)
    {
        context.Response.StatusCode =
            statusCode;

        context.Response.ContentType =
            "application/problem+json";

        var problem =
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };

        await context.Response
            .WriteAsJsonAsync(problem);
    }
}
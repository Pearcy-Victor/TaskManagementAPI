using System.Text.Json;

namespace TaskManagementAPI.Middleware;

// Purpose:     Catch any unhandled exception that bubbles out of a controller
//              and turn it into a JSON response with a single "message" field,
//              per the project specification.
// Why it exists: Without this, an exception produces a default ASP.NET error
//              page (or, in Production, a generic 500 with no body). The spec
//              requires a STANDARDIZED JSON shape, so we own the writing here.
// Pipeline role: Must be registered FIRST in Program.cs (UseExceptionHandlingMiddleware)
//                so it wraps every downstream component. By the time control
//                reaches this middleware for an error, the response has NOT
//                started yet — we have full freedom to set the status code
//                and body.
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
            // Hand control to the rest of the pipeline. If anything below us
            // throws, execution returns here.
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        // Choose a status code based on the exception type. Most apps
        // introduce a hierarchy of custom exceptions (NotFoundException,
        // ValidationException, etc.) — here we use a simple if-chain
        // to keep the tutorial focused.
        int statusCode = exception switch
        {
            ArgumentException        => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            KeyNotFoundException     => StatusCodes.Status404NotFound,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            _                        => StatusCodes.Status500InternalServerError
        };

        // 500s are server bugs — log them with full detail. 4xx errors are
        // the client's fault — log at Information level so we still see them
        // without flooding the error log.
        if (statusCode >= 500)
            _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
        else
            _logger.LogInformation("Request rejected with {StatusCode}: {Message}", statusCode, exception.Message);

        // Don't try to write a body if the response has already started —
        // that would throw and mask the original exception.
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        // The exact shape the spec asked for: a single "message" property.
        var body = new { message = exception.Message };
        var json = JsonSerializer.Serialize(body);
        await context.Response.WriteAsync(json);
    }
}

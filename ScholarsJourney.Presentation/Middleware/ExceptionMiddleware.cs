using System.Net;
using System.Text.Json;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Only log and handle unexpected exceptions
        _logger.LogError(exception, "❌ Unexpected error at {Path}", context.Request.Path);

        context.Response.ContentType = "application/json";

        var statusCode = (int)HttpStatusCode.InternalServerError; // Default: 500 for unexpected errors

        var response = new
        {
            status = statusCode,
            error = "UnexpectedError",
            message = exception.Message, // Doesn't expose internal details
            path = context.Request.Path,
        };

        context.Response.Redirect("/Home/Error");

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
}

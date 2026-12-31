namespace WebAPI.Middlewares;

public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger, RequestDelegate next)
{
    private readonly ILogger<RequestLoggingMiddleware> _logger = logger;
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation("Request: {Method} {Path}", context.Request.Method, context.Request.Path);
        await _next(context);
        _logger.LogInformation("Response: {Method} {Path} {StatusCode}",
            context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
}

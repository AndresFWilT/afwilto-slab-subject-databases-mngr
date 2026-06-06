using Domain.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Adapters.In.Http.Middleware;

public sealed class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private Task HandleAsync(HttpContext ctx, Exception ex)
    {
        var (statusCode, code, message) = ex switch
        {
            NotFoundException e      => (404, e.Code, e.Message),
            DuplicateException e     => (409, e.Code, e.Message),
            UnauthorizedException e  => (401, e.Code, e.Message),
            DomainException e        => (400, e.Code, e.Message),
            _                        => (500, "INTERNAL_ERROR", ex.Message),
        };

        if (statusCode == 500)
            logger.LogError(ex, "Unhandled exception on {Method} {Path}", ctx.Request.Method, ctx.Request.Path);

        ctx.Response.StatusCode  = statusCode;
        ctx.Response.ContentType = "application/json";
        var body = JsonSerializer.Serialize(new { error = new { code, message } });
        return ctx.Response.WriteAsync(body);
    }
}

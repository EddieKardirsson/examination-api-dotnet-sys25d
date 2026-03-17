using System.Net;
using VaporApi.Common.Exceptions;
using VaporApi.Common.Models;

namespace VaporApi.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context) 
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, details) = exception switch
        {
            BadRequestException => (
                (int)HttpStatusCode.BadRequest,
                "Bad request",
                exception.Message),
            
            NotFoundException => (
                (int)HttpStatusCode.NotFound,
                "Resource not found",
                exception.Message),
            
            ConflictException => (
                (int)HttpStatusCode.Conflict,
                "A conflict occurred",
                exception.Message),
            
            _ => (
                (int)HttpStatusCode.InternalServerError,
                "An unexpected internal server error occurred",
                "Please try again later.")
        };

        if (exception is BadRequestException or NotFoundException or ConflictException)
        {
            logger.LogWarning(
                exception,
                "Handled exception for request {Method} {Path}: {Message}",
                context.Request.Method,
                context.Request.Path,
                exception.Message
            );
        }
        else
        {
            logger.LogError(
                exception,
                "Unhandled exception for request {Method} {Path}",
                context.Request.Method,
                context.Request.Path
            );
        }
        
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var errorResponse = new ApiErrorResponse(
            statusCode,
            message,
            details,
            DateTime.UtcNow
        );
        
        await context.Response.WriteAsJsonAsync(errorResponse);
    }
}
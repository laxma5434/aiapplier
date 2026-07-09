using System.Text.Json;
using AIJobCopilot.Domain.Exceptions;
using AIJobCopilot.WebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AIJobCopilot.WebAPI.Middleware;

/// <summary>
/// Global exception handling middleware that maps exceptions to standard error responses.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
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

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = exception switch
        {
            Application.Exceptions.ValidationException validationEx => HandleValidationException(validationEx),
            NotFoundException notFoundEx => HandleNotFoundException(notFoundEx),
            BusinessRuleException businessRuleEx => HandleBusinessRuleException(businessRuleEx),
            UnauthorizedAccessException unauthorizedEx => HandleUnauthorizedException(unauthorizedEx),
            _ => HandleUnexpectedException(exception)
        };

        LogException(exception, response.Status);

        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private static ErrorResponse HandleValidationException(Application.Exceptions.ValidationException ex)
    {
        var details = ex.Errors
            .SelectMany(kvp => kvp.Value.Select(msg => new { field = kvp.Key, message = msg }))
            .Cast<object>()
            .ToArray();

        return new ErrorResponse
        {
            Status = StatusCodes.Status400BadRequest,
            Error = "Validation Failed",
            Message = ex.Message,
            Details = details
        };
    }

    private static ErrorResponse HandleNotFoundException(NotFoundException ex)
    {
        return new ErrorResponse
        {
            Status = StatusCodes.Status404NotFound,
            Error = "Not Found",
            Message = ex.Message
        };
    }

    private static ErrorResponse HandleBusinessRuleException(BusinessRuleException ex)
    {
        return new ErrorResponse
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Error = "Business Rule Violation",
            Message = ex.Message
        };
    }

    private static ErrorResponse HandleUnauthorizedException(UnauthorizedAccessException ex)
    {
        return new ErrorResponse
        {
            Status = StatusCodes.Status401Unauthorized,
            Error = "Unauthorized",
            Message = "Authentication is required to access this resource."
        };
    }

    private ErrorResponse HandleUnexpectedException(Exception ex)
    {
        var message = _environment.IsDevelopment()
            ? ex.Message
            : "An unexpected error occurred. Please try again later.";

        return new ErrorResponse
        {
            Status = StatusCodes.Status500InternalServerError,
            Error = "Internal Server Error",
            Message = message
        };
    }

    private void LogException(Exception exception, int statusCode)
    {
        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
        }
        else if (statusCode == 401 || statusCode == 404)
        {
            _logger.LogWarning("Request failed with status {StatusCode}: {Message}", statusCode, exception.Message);
        }
        else
        {
            _logger.LogInformation("Request failed with status {StatusCode}: {Message}", statusCode, exception.Message);
        }
    }
}

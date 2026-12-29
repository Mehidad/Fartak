using System.Net;
using System.Text.Json;
using FluentValidation;

namespace Fartak.API.Framework
{
    public sealed class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger)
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
            // خطاهای اعتبارسنجی FluentValidation — ۴۰۰ با بدنهٔ { code, message, details }
            // هم‌شکل خطاهای دامنه (Result.Failure) تا فرانت یک‌شکل بخواند
            catch (ValidationException ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                var messages = ex.Errors
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .ToList();

                var validationResponse = JsonSerializer.Serialize(new
                {
                    code = "Validation.Failed",
                    message = messages.FirstOrDefault() ?? "ورودی ارسالی معتبر نیست.",
                    details = new { errors = messages }
                });
                await context.Response.WriteAsync(validationResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = ApiResponse.Failed(
                    "An unexpected error occurred.",
                    new[] { ex.Message });

                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
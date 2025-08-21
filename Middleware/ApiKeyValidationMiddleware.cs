using BankAPIMiddleware.Services;

namespace BankAPIMiddleware.Middleware
{
    public class ApiKeyValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiKeyValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IApiKeyService apiKeyService)
        {
            string? apiKey = context.Request.Headers["X-API-Key"];

            if (string.IsNullOrWhiteSpace(apiKey) || !apiKeyService.ValidateKey(apiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            await _next(context);
        }
    }
}

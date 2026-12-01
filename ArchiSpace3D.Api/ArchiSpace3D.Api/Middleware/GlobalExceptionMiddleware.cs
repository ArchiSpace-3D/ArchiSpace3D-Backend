using System.Net;

namespace ArchiSpace3D.Api.Middleware
{
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excepción no controlada en {Method} {Path} (TraceId: {TraceId})",
                    context.Request.Method, context.Request.Path, context.TraceIdentifier);

                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = ex switch
                {
                    UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                    KeyNotFoundException => (int)HttpStatusCode.NotFound,
                    ArgumentException => (int)HttpStatusCode.BadRequest,
                    _ => (int)HttpStatusCode.InternalServerError
                };

                string message = context.Response.StatusCode == (int)HttpStatusCode.InternalServerError
                    ? "Ocurrió un error interno en el servidor."
                    : ex.Message;

                await context.Response.WriteAsJsonAsync(new
                {
                    message,
                    traceId = context.TraceIdentifier
                });
            }
        }
    }
}

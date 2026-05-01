namespace UserManagementAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log the incoming request
            _logger.LogInformation(
                "[{Time}] Incoming Request: {Method} {Path}",
                DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                context.Request.Method,
                context.Request.Path
            );

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] --> {context.Request.Method} {context.Request.Path}");

            // Call the next middleware
            await _next(context);

            // Log the response
            _logger.LogInformation(
                "[{Time}] Response Status: {StatusCode}",
                DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                context.Response.StatusCode
            );

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] <-- Response: {context.Response.StatusCode}");
        }
    }
}

using System.Diagnostics;

namespace API.Middlewares
{
	public class LoggingMiddleware
	{
		private readonly ILogger<LoggingMiddleware> _logger;
		private readonly RequestDelegate _next;

		public LoggingMiddleware(
			RequestDelegate next,
			ILogger<LoggingMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			var stopwatch = Stopwatch.StartNew();

			var method = context.Request.Method;
			var path = context.Request.Path;

			#pragma warning disable CA1873 // Avoid potentially expensive logging
			_logger.LogInformation("Request Started: {Method} {Path}", method, path);

			await _next(context);

			stopwatch.Stop();

			#pragma warning disable CA1873 // Avoid potentially expensive logging
			_logger.LogInformation("Request Finished: {StatusCode} in {ElapsedMilliseconds}ms", context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
		}
	}
}

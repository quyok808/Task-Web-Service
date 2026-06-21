using Shared.Exceptions;
using Shared.Results;

namespace API.Middlewares
{
	public class ExceptionMiddleware
	{
		private readonly RequestDelegate _next;

		public ExceptionMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (BusinessException ex)
			{
				context.Response.StatusCode = ex.StatusCode;
				context.Response.ContentType = "application/json";

				var response = new ApiResponse<object>
				{
					Success = false,
					Message = ex.Message,
					StatusCode = ex.StatusCode
				};

				await context.Response.WriteAsJsonAsync(response);
			}
			catch (Exception)
			{
				context.Response.StatusCode = 500;

				await context.Response.WriteAsJsonAsync(new ApiResponse<object>
				{
					Success = false,
					Message = "Internal server error",
					StatusCode = 500
				});
			}
		}
	}
}

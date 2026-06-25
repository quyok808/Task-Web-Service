using Shared.Exceptions;
using Shared.Results;
using StatusCode = Shared.Constants.AppConstants.StatusCode;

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
                context.Response.StatusCode = (int)ex.StatusCode;
                context.Response.ContentType = "application/json";

                var errors = new List<Error>
                {
                    new Error
                    {
                        ErrorCode = ex.StatusCode.ToString(),
                        ErrorMessage = ex.Message
                    }
                };
                var response = new ApiResponse<object>
                {
                    StatusCode = ex.StatusCode,
                    Errors = errors
                };

                await context.Response.WriteAsJsonAsync(response);
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;

                await context.Response.WriteAsJsonAsync(new ApiResponse<object>
                {
                    StatusCode = StatusCode.InternalServerError
                });
            }
        }
    }
}

using Shared.Constants;
using Shared.Results;

namespace Shared.Utilities
{
    public static class ApiResponseFactory
    {
        public static ApiResponse<T> Success<T>(T data)
        {
            return new ApiResponse<T>
            {
                Data = data,
                StatusCode = AppConstants.StatusCode.OK
            };
        }

        public static ApiResponse<T> Fail<T>(List<Error> errors, AppConstants.StatusCode statusCode = AppConstants.StatusCode.BadRequest)
        {
            return new ApiResponse<T>
            {
                StatusCode = statusCode,
                Errors = errors
            };
        }
    }
}

using static Shared.Constants.AppConstants;

namespace Shared.Results
{
    public class Error
    {
        public string? Field { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public List<Error> Errors { get; set; } = [];
        public StatusCode StatusCode { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(T data)
        {
            StatusCode = StatusCode.OK;
            Data = data;
        }

        public ApiResponse(StatusCode statusCode, List<Error> errors)
        {
            StatusCode = statusCode;
            Errors = errors;
        }

        public ApiResponse(StatusCode statusCode, List<Error> errors, T data)
        {
            StatusCode = statusCode;
            Errors = errors;
            Data = data;
        }
    }
}

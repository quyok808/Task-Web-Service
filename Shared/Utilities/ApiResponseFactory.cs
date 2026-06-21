using Shared.Results;

namespace Shared.Utilities
{
	public static class ApiResponseFactory
	{
		public static ApiResponse<T> Success<T>(T data, string message = "Success")
		{
			return new ApiResponse<T>
			{
				Success = true,
				Message = message,
				Data = data,
				StatusCode = 200
			};
		}

		public static ApiResponse<T> Fail<T>(string message, int statusCode = 400)
		{
			return new ApiResponse<T>
			{
				Success = false,
				Message = message,
				StatusCode = statusCode
			};
		}
	}
}

namespace Shared.Constants
{
	public static class AppConstants
	{
		public const int maxItemsPerPage = 20;
		public const int defaultPageNumber = 1;

		public enum StatusCode
		{
			Created = 201,
			OK = 200,
			Unauthorized = 401,
			Forbidden = 403,
			NotFound = 404,
			InternalServerError = 500,
			Conflict = 409,
			TooManyRequests = 429
		}
	}
}

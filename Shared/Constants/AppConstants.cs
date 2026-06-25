namespace Shared.Constants
{
    public static class AppConstants
    {
        public const int maxItemsPerPage = 20;
        public const int defaultPageNumber = 1;

        public enum StatusCode
        {
            OK = 200,
            Created = 201,
            BadRequest = 400,
            Unauthorized = 401,
            Forbidden = 403,
            NotFound = 404,
            Conflict = 409,
            TooManyRequests = 429,
            InternalServerError = 500
        }
    }
}

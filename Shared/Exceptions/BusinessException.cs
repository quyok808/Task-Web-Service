using StatusCode = Shared.Constants.AppConstants.StatusCode;

namespace Shared.Exceptions
{
    public class BusinessException : Exception
    {
        public StatusCode StatusCode { get; }

        public BusinessException(string message, StatusCode statusCode = StatusCode.BadRequest)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}

namespace BookingManagementSystem.Domain.Exceptions
{
    public class AppException : Exception
    {
        public string? ErrorCode { get; private set; }

        public AppException(string message) : base(message)
        {
        }
        public AppException(string message, string errorCode = "UNHANDLED_ERROR")
            : base(message)
        {
            ErrorCode = errorCode;
        }
        public AppException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public AppException AddErrorCode(string errorCode)
        {
            ErrorCode = errorCode;
            return this;
        }
    }
}

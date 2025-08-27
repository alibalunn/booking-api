namespace BookingManagementSystem.Application.Exceptions
{
    public static class ExceptionExtensions
    {
        private const string ErrorCodeKey = "ErrorCode";

        public static void AddErrorCode(this Exception ex, string errorCode = "UNHANDLED_ERROR")
        {
            if (!ex.Data.Contains(ErrorCodeKey))
            {
                ex.Data[ErrorCodeKey] = errorCode;
            }
        }

        public static string GetErrorCode(this Exception ex)
        {
            return ex.Data.Contains(ErrorCodeKey) ? ex.Data[ErrorCodeKey]?.ToString() ?? "" : "UNHANDLED_ERROR";
        }
    }
}

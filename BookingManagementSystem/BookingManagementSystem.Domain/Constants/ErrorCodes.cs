namespace BookingManagementSystem.Domain.Constants
{
    public static class ErrorCodes
    {
        public const string UnauthorizedAccess = "UNAUTHORIZED_ACCESS";
        public const string InvalidUser = "INVALID_USER";
        public const string WrongUsernameOrPassword = "WRONG_USERNAME_OR_PASSWORD";
        public const string NotFound = "NOT_FOUND";
        public const string PasswordCantIncludeUsername = "PASSWORD_CANT_INCLUDE_USERNAME";
        public const string AlreadyExists = "ALREADY_EXISTS";
        public const string StockOutOfRange = "STOCK_OUT_OF_RANGE";
    }
}

using BookingManagementSystem.Domain.Constants;

namespace BookingManagementSystem.Domain.Exceptions
{
    public class InvalidUserException : AppException
    {
        public InvalidUserException(string message = "Invalid user")
            : base(message, ErrorCodes.InvalidUser) { }
    }
}

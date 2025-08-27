using BookingManagementSystem.Domain.Constants;

namespace BookingManagementSystem.Domain.Exceptions
{
    public class WrongUsernameOrPasswordException : AppException
    {
        public WrongUsernameOrPasswordException(string message = "Wrong username or password")
            : base(message, ErrorCodes.WrongUsernameOrPassword) { }
    }
}

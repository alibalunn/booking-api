namespace BookingManagementSystem.Domain.Exceptions
{
    public class DomainValidationException : Exception
    {
        public string ErrorCode { get; }

        public DomainValidationException(string message, string errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}

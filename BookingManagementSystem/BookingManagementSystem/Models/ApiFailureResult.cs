namespace BookingManagementSystem.WebApi.Models
{
    public class ApiFailureResult
    {
        public bool Status { get; set; } = false;
        public string Message { get; set; }
        public string Code { get; set; }

        public ApiFailureResult(string message, string code)
        {
            Message = message;
            Code = code;
        }
    }
}

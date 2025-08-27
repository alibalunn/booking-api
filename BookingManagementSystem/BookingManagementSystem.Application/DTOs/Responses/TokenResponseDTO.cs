namespace BookingManagementSystem.Application.DTOs.Responses
{
    public class TokenResponseDTO
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}

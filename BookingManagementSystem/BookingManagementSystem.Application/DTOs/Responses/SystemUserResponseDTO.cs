namespace BookingManagementSystem.Application.DTOs.Responses
{
    public class SystemUserResponseDto
    {
        public int SystemUserId { get; set; }
        public string UserName { get; set; }
        public string HashedPassword { get; set; }
        public string Role { get; set; }
    }
}

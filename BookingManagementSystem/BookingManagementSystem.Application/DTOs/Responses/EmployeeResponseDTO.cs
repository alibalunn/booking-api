using BookingManagementSystem.Domain.Enums;

namespace BookingManagementSystem.Application.DTOs.Responses
{
    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? ImagePath { get; set; }
        public Gender Gender { get; set; }
    }
}

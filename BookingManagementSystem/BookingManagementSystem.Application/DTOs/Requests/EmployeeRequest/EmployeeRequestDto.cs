using BookingManagementSystem.Domain.Enums;

namespace BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest
{
    public class EmployeeRequestDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public Gender Gender { get; set; }
    }
}

using BookingManagementSystem.Application.DTOs.Requests.Pagination;

namespace BookingManagementSystem.Application.DTOs.Requests.EmployeeRequest
{
    public class EmployeeFilterRequestDto : PaginationRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}

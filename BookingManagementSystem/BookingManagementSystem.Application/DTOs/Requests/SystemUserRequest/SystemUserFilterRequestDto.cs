using BookingManagementSystem.Application.DTOs.Requests.Pagination;

namespace BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest
{
    public class SystemUserFilterRequestDto : PaginationRequest
    {
        public string UserName { get; set; }
        public string Role { get; set; }
    }
}

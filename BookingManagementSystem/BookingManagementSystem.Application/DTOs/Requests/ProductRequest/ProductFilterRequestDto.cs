using BookingManagementSystem.Application.DTOs.Requests.Pagination;

namespace BookingManagementSystem.Application.DTOs.Requests.ProductRequest
{
    public class ProductFilterRequestDto : PaginationRequest
    {
        public string Name { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? MinPrice { get; set; }
    }
}

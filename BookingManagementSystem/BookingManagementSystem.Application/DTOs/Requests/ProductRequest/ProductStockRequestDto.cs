using BookingManagementSystem.Domain.Enums;

namespace BookingManagementSystem.Application.DTOs.Requests.ProductRequest
{
    public class ProductStockRequestDto
    {
        public int Quantity { get; set; }
        public StockChangeType AmountType { get; set; }
    }
}

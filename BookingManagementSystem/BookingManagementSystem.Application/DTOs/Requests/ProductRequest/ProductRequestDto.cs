namespace BookingManagementSystem.Application.DTOs.Requests.ProductRequest
{
    public class ProductRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int StockQuantity { get; set; }
    }
}

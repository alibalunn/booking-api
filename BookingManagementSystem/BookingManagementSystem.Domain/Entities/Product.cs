
namespace BookingManagementSystem.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int StockQuantity { get; set; }
        public ICollection<SaledProduct> PurchasedProducts { get; set; }
        public ICollection<BookingProduct> BookingProducts { get; set; }
    }
}

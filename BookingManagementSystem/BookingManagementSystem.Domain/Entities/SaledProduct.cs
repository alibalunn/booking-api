namespace BookingManagementSystem.Domain.Entities
{
    public class SaledProduct : BaseEntity
    {
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int Quantity { get; set; }
        public DateTime PurchasedDate { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}

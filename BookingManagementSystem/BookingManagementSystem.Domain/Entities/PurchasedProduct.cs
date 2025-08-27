namespace BookingManagementSystem.Domain.Entities
{
    public class PurchasedProduct : BaseEntity
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
        public string SupplierName { get; set; }
        public DateTime PurchasedDate { get; set; }
        public string? Note { get; set; }
        public Product Product { get; set; }
        public int ProductId { get; set; }
    }
}

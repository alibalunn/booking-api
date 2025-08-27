namespace BookingManagementSystem.Domain.Entities
{
    public class BookingProduct : BaseEntity
    {
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}

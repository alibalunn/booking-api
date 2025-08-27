namespace BookingManagementSystem.Domain.Entities
{
    public class BookingCustomer : BaseEntity
    {
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}

namespace BookingManagementSystem.Domain.Entities
{
    public class BookingService : BaseEntity
    {
        public decimal Price { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public int ServiceId { get; set; }
        public Service Service { get; set; }
    }
}

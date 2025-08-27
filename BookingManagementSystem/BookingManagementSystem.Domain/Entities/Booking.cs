namespace BookingManagementSystem.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalDiscountedPrice { get; set; }
        public string DiscountNode { get; set; }
        public ICollection<BookingEmployee> BookingEmployees { get; set; }
        public ICollection<BookingCustomer> BookingCustomers { get; set; }
        public ICollection<BookingService> BookingServices { get; set; }
        public ICollection<BookingProduct> BookingProducts { get; set; }
    }
}

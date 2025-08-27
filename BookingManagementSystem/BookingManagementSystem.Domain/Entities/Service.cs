
namespace BookingManagementSystem.Domain.Entities
{
    public class Service : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime PredicateServiceDate { get; set; }
        public decimal Price { get; set; }
        public ICollection<BookingService> BookingServices { get; set; }
    }
}

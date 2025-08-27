namespace BookingManagementSystem.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public int? Age { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? ImagePath { get; set; }
        public bool? Gender { get; set; }
        public ICollection<BookingCustomer> BookingCustomers { get; set; }
    }
}

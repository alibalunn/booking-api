using BookingManagementSystem.Domain.Enums;

namespace BookingManagementSystem.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? ImagePath { get; set; }
        public Gender Gender { get; set; }
        public SystemUser? SystemUser { get; set; }
        public ICollection<BookingEmployee> BookingEmployees { get; set; }
    }
}

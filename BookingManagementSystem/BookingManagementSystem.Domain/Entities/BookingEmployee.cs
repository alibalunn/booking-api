namespace BookingManagementSystem.Domain.Entities
{
    public class BookingEmployee : BaseEntity
    {
        public string OperationName { get; set; }
        public string OperationDescription { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}

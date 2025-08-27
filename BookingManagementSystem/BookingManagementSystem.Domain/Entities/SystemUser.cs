namespace BookingManagementSystem.Domain.Entities
{
    public class SystemUser : BaseEntity
    {
        public string UserName { get; set; }
        public string HashedPassword { get; set; }
        public string Role { get; set; }
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public RefreshToken? RefreshToken { get; set; }
    }
}

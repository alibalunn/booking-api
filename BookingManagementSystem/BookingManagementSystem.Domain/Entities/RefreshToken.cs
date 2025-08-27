using System.ComponentModel.DataAnnotations;

namespace BookingManagementSystem.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public string Token { get; set; }
        public int MaxRetryCount { get; set; }
        public DateTime ExpireDate { get; set; }
        
        public int SystemUserId { get; set; }
        public SystemUser SystemUser { get; set; }
    }
}

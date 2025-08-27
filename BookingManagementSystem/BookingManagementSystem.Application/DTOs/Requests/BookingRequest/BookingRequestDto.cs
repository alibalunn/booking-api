namespace BookingManagementSystem.Application.DTOs.Requests.BookingRequest
{
    public class BookingRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string? DiscountNote { get; set; }
        public int CustomerId { get; set; }
    }
}


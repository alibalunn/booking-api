namespace BookingManagementSystem.Application.Interfaces.Managers
{
    public interface IBookingManager
    {
        public Task CreateBookingAsync();
        public Task CancelBookingAsync();
        public Task RescheduleBookingAsync();
        public Task GetBookingDetailsById();
        public Task GetBookingsByDate();
    }
}

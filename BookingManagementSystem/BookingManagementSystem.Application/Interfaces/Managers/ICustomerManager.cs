namespace BookingManagementSystem.Application.Interfaces.Managers
{
    public interface ICustomerManager
    {
        public Task AddCustomerAsync();
        public Task RemoveCustomerAsync();
        public Task ModifyCustomerAsync();
    }
}

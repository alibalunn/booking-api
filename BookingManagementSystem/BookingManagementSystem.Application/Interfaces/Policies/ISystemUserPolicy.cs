namespace BookingManagementSystem.Application.Interfaces.Policies
{
    public interface ISystemUserPolicy
    {
        public bool ValidatePassword(string username, string password);
    }
}

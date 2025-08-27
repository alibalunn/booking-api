using BookingManagementSystem.Application.Interfaces.Policies;

namespace BookingManagementSystem.Infrastructure.Policies
{
    public class SystemUserPolicy : ISystemUserPolicy
    {
        public bool ValidatePassword(string username, string password)
        {
            var lowerCaseUserName = username.ToLower();
            var lowerCasePassword = password.ToLower();

            return !lowerCasePassword.Contains(lowerCaseUserName);
        }
    }
}

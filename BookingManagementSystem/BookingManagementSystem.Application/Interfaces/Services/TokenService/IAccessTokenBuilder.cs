namespace BookingManagementSystem.Application.Interfaces.Services.TokenService
{
    public interface IAccessTokenBuilder
    {
        public string Build(string username);
    }
}

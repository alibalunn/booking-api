namespace BookingManagementSystem.Application.Interfaces.Services.Filters
{
    public interface IFilterBuilder<T> : IFilterExpressionBuilder<T>
    {
        public IQueryable<T> Build();
    }
}

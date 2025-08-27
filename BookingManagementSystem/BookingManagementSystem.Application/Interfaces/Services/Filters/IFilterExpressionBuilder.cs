using System.Linq.Expressions;

namespace BookingManagementSystem.Application.Interfaces.Services.Filters
{
    public interface IFilterExpressionBuilder<T>
    {
        public IFilterBuilder<T> SetProperty<TProperty>(Expression<Func<T, TProperty>> propertySelector);
        public IFilterBuilder<T> Where(Expression<Func<T, bool>> predicate);
        public IFilterBuilder<T> StartsWith(string text);
        public IFilterBuilder<T> EndsWith(string text);
        public IFilterBuilder<T> Contains(string text);
        public IFilterBuilder<T> NonCapitalize();
        public IFilterBuilder<T> WithPagination(int pageNumber, int pageSize);
    }
}

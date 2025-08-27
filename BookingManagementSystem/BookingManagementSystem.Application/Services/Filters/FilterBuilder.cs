using BookingManagementSystem.Application.Interfaces.Services.Filters;
using System.Linq.Expressions;

namespace BookingManagementSystem.Application.Services.Filters
{
    public class FilterBuilder<T> : FilterExpressionBase<T>, IFilterBuilder<T>
    {
        private IQueryable<T> _query;
        private Expression<Func<T, object>> _currentProperty;
        private int? _pageNumber, _pageSize;

        public FilterBuilder(IQueryable<T>? source)
        {
            if (source == null)
                throw new ArgumentNullException("Please enter target source for FilterBuilder");

            _query = source;
        }

        public IQueryable<T> Build() {
            var filteredQuery = BuildQuery(_query);
            
            if(_pageNumber.HasValue && _pageSize.HasValue)
            {
                filteredQuery = filteredQuery
                    .Skip((_pageNumber.Value - 1) * _pageSize.Value)
                    .Take(_pageSize.Value);
            }

            return filteredQuery;
        } 

        public IFilterBuilder<T> Contains(string text)
        {
            if(_currentProperty == null)
                throw new InvalidOperationException("SetProperty must be called first.");

            if (text == null)
                return this;

            var parameter = _currentProperty.Parameters[0];
            var expression = _currentProperty.Body;

            var targetMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) });

            var call = Expression.Call(Expression.Convert(expression, typeof(string)), targetMethod, Expression.Constant(text));

            AddExpression(Expression.Lambda<Func<T, bool>>(call, parameter));

            return this;
        }

        public IFilterBuilder<T> EndsWith(string text)
        {
            if(_currentProperty == null)
                throw new InvalidOperationException("SetProperty must be called first.");

            if (text == null)
                return this;

            var parameter = _currentProperty.Parameters[0];
            var expression = _currentProperty.Body;

            var targetMethod = typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) });
            var call = Expression.Call(Expression.Convert(expression, typeof(string)), targetMethod, Expression.Constant(text));

            AddExpression(Expression.Lambda<Func<T, bool>>(call, parameter));

            return this;
        }

        public IFilterBuilder<T> NonCapitalize()
        {
            if (_currentProperty == null)
                throw new InvalidOperationException("SetProperty must be called first.");

            var parameter = _currentProperty.Parameters[0];
            var expression = _currentProperty.Body;

            var toLowerCaseMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes);
            var call = Expression.Call(Expression.Convert(expression, typeof(string)), toLowerCaseMethod);

            _currentProperty = Expression.Lambda<Func<T, object>>(
                Expression.Convert(call, typeof(object)), parameter);

            return this;
        }

        public IFilterBuilder<T> SetProperty<TProperty>(Expression<Func<T, TProperty>> propertySelector)
        {
            _currentProperty = Expression.Lambda<Func<T, object>>(
                Expression.Convert(propertySelector.Body, typeof(object)),
                propertySelector.Parameters);

            return this;
        }

        public IFilterBuilder<T> StartsWith(string text)
        {
            if (_currentProperty == null)
                throw new InvalidOperationException("SetProperty must be called first.");

            if (text == null)
                return this;

            var parameter = _currentProperty.Parameters[0];
            var expression = _currentProperty.Body;

            var targetMethod = typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) });
            var call = Expression.Call(Expression.Convert(expression, typeof(string)), targetMethod, Expression.Constant(text));

            AddExpression(Expression.Lambda<Func<T, bool>>(call, parameter));

            return this;
        }

        public IFilterBuilder<T> Where(Expression<Func<T, bool>> predicate)
        {
            AddExpression(predicate);

            return this;
        }

        public IFilterBuilder<T> WithPagination(int pageNumber, int pageSize)
        {
            if (pageNumber < 0)
                throw new ArgumentOutOfRangeException(nameof(pageNumber));

            if (pageSize < 0)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

            _pageNumber = pageNumber;
            _pageSize = pageSize;

            return this;
        }
    }
}

using System.Linq.Expressions;

namespace BookingManagementSystem.Application.Services.Filters
{
    public abstract class FilterExpressionBase<T>
    {
        protected Expression<Func<T, bool>> _combinedExpression;
        protected void AddExpression(Expression<Func<T, bool>> expression)
        {
            if (_combinedExpression == null)
                _combinedExpression = expression;

            else
            {
                var parameter = _combinedExpression.Parameters[0];
                var combined = Expression.AndAlso(_combinedExpression.Body, Expression.Invoke(expression, parameter));

                _combinedExpression = Expression.Lambda<Func<T, bool>>(combined, parameter);
            }
        }

        protected virtual IQueryable<T> BuildQuery(IQueryable<T> query)
        {
            if (_combinedExpression == null)
                return query;

            return query.Where(_combinedExpression);
        }
    }
}

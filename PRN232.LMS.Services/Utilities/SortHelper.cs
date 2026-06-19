using System.Linq.Expressions;

namespace PRN232.LMS.Services.Utilities;

public static class SortHelper
{
    public static IQueryable<T> Apply<T, TKey>(
        IQueryable<T> query,
        ref IOrderedQueryable<T>? orderedQuery,
        Expression<Func<T, TKey>> keySelector,
        bool descending)
    {
        if (orderedQuery is null)
        {
            orderedQuery = descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
        }
        else
        {
            orderedQuery = descending ? orderedQuery.ThenByDescending(keySelector) : orderedQuery.ThenBy(keySelector);
        }

        return orderedQuery;
    }
}

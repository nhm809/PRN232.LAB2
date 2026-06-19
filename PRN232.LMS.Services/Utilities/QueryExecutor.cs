using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.Services.Utilities;

public static class QueryExecutor
{
    public static async Task<PagedResult<TEntity>> ToPagedResultAsync<TEntity>(
        IQueryable<TEntity> query,
        ResourceQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var (page, size) = QueryParameterHelper.NormalizePaging(parameters);
        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PagedResult<TEntity>(items, page, size, totalItems);
    }
}

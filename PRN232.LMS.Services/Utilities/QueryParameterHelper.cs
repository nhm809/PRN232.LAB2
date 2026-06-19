using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.Services.Utilities;

public sealed record SortDescriptor(string Field, bool Descending);

public static class QueryParameterHelper
{
    public static IReadOnlySet<string> ParseCsv(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        return value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public static IReadOnlyList<SortDescriptor> ParseSort(string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
        {
            return [];
        }

        return sort.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(token =>
            {
                var descending = token.StartsWith('-');
                var field = descending ? token[1..] : token;
                return new SortDescriptor(field, descending);
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Field))
            .ToList();
    }

    public static (int Page, int Size) NormalizePaging(ResourceQueryParameters parameters)
    {
        var page = parameters.Page < 1 ? 1 : parameters.Page;
        var size = parameters.Size < 1 ? 10 : Math.Min(parameters.Size, 100);
        return (page, size);
    }
}

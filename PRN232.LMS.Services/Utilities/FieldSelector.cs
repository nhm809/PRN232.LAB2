using System.Reflection;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.Services.Utilities;

public static class FieldSelector
{
    public static CollectionResponse ToCollectionResponse<T>(
        IReadOnlyList<T> items,
        PaginationMetadata pagination,
        ResourceQueryParameters parameters)
    {
        return new CollectionResponse
        {
            Items = SelectFields(items, parameters),
            Pagination = pagination
        };
    }

    private static List<object> SelectFields<T>(IEnumerable<T> items, ResourceQueryParameters parameters)
    {
        var selectedFields = QueryParameterHelper.ParseCsv(parameters.Fields).ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (selectedFields.Count == 0)
        {
            return items.Cast<object>().ToList();
        }

        foreach (var expandedField in QueryParameterHelper.ParseCsv(parameters.Expand))
        {
            foreach (var alias in GetExpansionAliases(expandedField))
            {
                selectedFields.Add(alias);
            }
        }

        return items.Select(item => SelectObject(item, selectedFields)).ToList();
    }

    private static object SelectObject<T>(T item, IReadOnlySet<string> selectedFields)
    {
        if (item is null)
        {
            return new SelectedFieldsResponse();
        }

        var result = new SelectedFieldsResponse();
        var properties = item.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);

        foreach (var property in properties)
        {
            var jsonName = ToCamelCase(property.Name);
            if (selectedFields.Contains(property.Name) || selectedFields.Contains(jsonName))
            {
                result.Fields[jsonName] = property.GetValue(item);
            }
        }

        return result;
    }

    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || char.IsLower(value[0]))
        {
            return value;
        }

        return char.ToLowerInvariant(value[0]) + value[1..];
    }

    private static IEnumerable<string> GetExpansionAliases(string value)
    {
        yield return value;

        switch (value.ToLowerInvariant())
        {
            case "course":
            case "courses":
                yield return "courses";
                yield return "enrollments";
                break;
            case "student":
            case "students":
            case "enrollment":
            case "enrollments":
                yield return "enrollments";
                break;
        }
    }
}

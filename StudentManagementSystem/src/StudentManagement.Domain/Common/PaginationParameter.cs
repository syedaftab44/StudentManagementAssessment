namespace StudentManagement.Domain.Common;

public class PaginationParameter
{
    private string _orderBy = "CreatedDate";

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 100;

    public string? SearchTerm { get; set; }

    public string OrderBy
    {
        get => _orderBy;
        set => _orderBy = string.IsNullOrWhiteSpace(value)
            ? "CreatedDate"
            : ToPascalCase(value);
    }

    public string SortOrder { get; set; } = "Descending";

    private static string ToPascalCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "CreatedDate";

        return char.ToUpperInvariant(value[0]) + value[1..];
    }
}

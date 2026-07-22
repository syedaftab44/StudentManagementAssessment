namespace StudentManagement.Domain.Common;

public class PagedList<T>
{
    public List<T>? Items { get; set; }

    public long TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }
}

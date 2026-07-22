using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.Common;

namespace StudentManagement.Application.Extensions;

public static class PagedListExtension
{
    public static async Task<PagedList<T>> ToPagedListAsync<T>(this IQueryable<T> list, PaginationParameter paginationParameters)
    {
        var count = await list.LongCountAsync();
        var items = await list.Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize).Take(paginationParameters.PageSize).ToListAsync();
        var totalPage = (int)Math.Ceiling((decimal)count / paginationParameters.PageSize);
        totalPage = totalPage == 0 ? 1 : totalPage;
        return new PagedList<T>
        {
            Items = items,
            PageNumber = paginationParameters.PageNumber,
            TotalPages = totalPage,
            PageSize = paginationParameters.PageSize,
            TotalCount = count
        };
    }
}

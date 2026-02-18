namespace Application.Common.Models;

public class RequestPageQuery
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PageDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

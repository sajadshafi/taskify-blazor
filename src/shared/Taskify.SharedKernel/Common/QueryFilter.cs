namespace Taskify.SharedKernel.Common;

public class QueryFilter
{
    public string SearchText { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public SortFilter? SortFilter { get; set; }
}

public class SortFilter
{
    public string SortByColumn { get; set; } = string.Empty;
    public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
}

public enum SortDirection
{
    Ascending = 0,
    Descending = 1
}
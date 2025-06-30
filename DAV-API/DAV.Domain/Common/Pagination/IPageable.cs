namespace DAV.Domain.Common.Pagination
{
    public interface IPageable
    {
        int Offset { get; }
        int PageNumber { get; set; }
        int PageSize { get; set; }
    }
}
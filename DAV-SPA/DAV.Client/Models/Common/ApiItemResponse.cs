namespace Models.Common
{
    public class ApiItemResponse<T> where T : class
    {
        public ApiItemResponse()
        {
            Data = new List<T>();
            Meta = new Meta();
        }

        public List<T> Data { get; set; }
        public Meta Meta { get; set; }
    }

    public class Meta
    {
        public Meta()
        {
            Pagination = new Pagination();
        }

        public Pagination Pagination { get; set; }
    }

    public class Pagination
    {
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}

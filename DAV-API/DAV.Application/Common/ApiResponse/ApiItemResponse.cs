using System.Collections.Generic;

namespace DAV.Application.Common.ApiResponse
{
    public class ApiItemResponse<T> where T : class
    {

        public ApiItemResponse()
        {
            Data = new List<T>();
            Meta = new Meta();
        }
     

        public class ApiResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<T> Data { get; set; }
        public Meta Meta { get; set; }
    }


    public class SuccessResponse<T>
    {
        public T Data { get; set; }
        public bool Success { get; set; } = true;

        public SuccessResponse(T data)
        {
            Data = data;
        }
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
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
public class ApiSingleItemResponse<T> where T : class
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
}
public class ErrorResponse
{
    public string ErrorMessage { get; set; }
    public bool Success { get; set; } = false;

    public ErrorResponse(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }
}
namespace DAV.Client.Models.Common;

public class ApiDetailResponse<T> where T : class
{
    public T Data { get; set; }
}

//public class ApiDetailResponseNullable<T>
//{
//    public T? Data { get; set; }
//    public bool IsSuccessful { get; set; } = true;
//    public string? Message { get; set; }

//    public ApiDetailResponseNullable()
//    {
//    }
//    public ApiDetailResponseNullable(T? data, bool isSuccess, string? message)
//    {
//        Data = data;
//        IsSuccessful = isSuccess;
//        Message = message;
//    }
//}

public class ApiProblemDetail
{
    public string? Title { get; set; }
    public int? Status { get; set; }
    public string? Detail { get; set; }
    public string? Instance { get; set; }
    public string? Type { get; set; }
}
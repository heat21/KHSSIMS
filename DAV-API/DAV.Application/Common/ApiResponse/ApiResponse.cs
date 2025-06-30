using System;
using System.Collections.Generic;
using System.Text;

namespace DAV.Application.Common.ApiResponse
{
    public class ApiResponse
    {
        public ApiResponse()
        {
            Errors = new List<Error>();
        }

        public string Message { get; set; }

        public bool Succeeded { get; set; }

        public List<Error> Errors { get; set; }

        public object Response { get; set; }
    }
    public class ApiDetailResponse<T>
    {
        public T Data { get; set; }
        public bool Success { get; set; } = true;
        public string? Message { get; set; }
    }
    public class ApiDetailResponseNullable<T>
    {
        public T? Data { get; set; }
        public bool IsSuccessful { get; set; } = true;
        public string? Message { get; set; }

        public ApiDetailResponseNullable()
        {
        }
        public ApiDetailResponseNullable(T? data, bool isSuccess, string? message)
        {
            Data = data;
            IsSuccessful = isSuccess;
            Message = message;
        }
    }
    public class Error
    {
        public string Code { get; set; }

        public string Description { get; set; }
    }
}

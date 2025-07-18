using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Common
{
    public class DateFilter
    {
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }
    // PagedResponse.cs

        public class PagedResponse<T>
        {
            public bool Succeeded { get; set; } = true;
            public string Message { get; set; }
            public List<T> Items { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
            public int TotalCount { get; set; }
            public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);

            public PagedResponse()
            {
                Items = new List<T>();
            }

            public PagedResponse(List<T> items, int count, int pageNumber, int pageSize)
            {
                Items = items;
                TotalCount = count;
                PageNumber = pageNumber;
                PageSize = pageSize;
            }
        }
    }


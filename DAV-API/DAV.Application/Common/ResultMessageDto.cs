using System;
using System.Collections.Generic;
using System.Text;

namespace DAV.Application.Common
{
    public class ResultMessageDto
    {
        public int Id { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination
{
    public class ExamResultSearchDto
    {
		public int? ApplicantId { get; set; }
		public DateTime? ExamDate { get; set; } 
        public string? FullNames { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000000;

    }
}

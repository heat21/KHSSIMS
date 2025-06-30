
using DAV.Client.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ReportDtos
{
    public class ExamFinshedReportDto
    {
       
            public required string LicenseType { get; set; }
            public List<ExamFinshedDetailDto> DetailDtos { get; set; }
        }

        public class ExamFinshedDetailDto
        {
            public required string ExamType { get; set; }
            public int Total { get; set; }
            public string? LicenseType { get; set; }
        }
    }

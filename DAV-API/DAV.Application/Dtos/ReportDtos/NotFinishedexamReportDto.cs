using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ReportDtos
{
    public class ExamNotFinshedReportDto
    {
        public required string LicenseType { get; set; }
        public List<ExamNoFinshedDetailDto> DetailDtos { get; set; }
    }

    public class ExamNoFinshedDetailDto
    {
        public required string ExamType { get; set; }
        public int Total { get; set; }
    }
}

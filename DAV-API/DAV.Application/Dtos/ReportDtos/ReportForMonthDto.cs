using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ReportDtos
{
    public class ReportForMonthDto
    {

        public required string Result { get; set; }
        public int Total { get; set; }
    }
}

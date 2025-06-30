using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ReportDtos
{
    public class PassFailReportDto
    {      
      
        public required string TrainingCenter { get; set; }
        public int NotTakingExam { get; set; }
        public int Passed { get; set; }
        public int Failed { get; set; }
        public int Total { get; set; }
        public decimal PercentNotTakingExam { get; set; }
        public decimal PercentPassed { get; set; }
        public decimal PercentFailed { get; set; }

    }
}

using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto
{
    public class ApplicantExamScheduleDto:AuditableDto
    {
        public int ApplicantExamScheduleId { get; set; }
        public int ExamScheduleId { get; set; }
        public int? PaymentOrderId { get; set; }
        public string? FullName { get; set; }
        public int ApplicantId { get; set; }
       public int LicenseTypeId { get; set; }
        public ScheduleStatus Status { get; set; }
        //public DateTime? ExamDate { get; set; }
        //public int? ExamPlaceId { get; set; }
        //public int? ExamShiftId { get; set; }
        //public  ExamType ExamType { get; set; }
        //public int? Score { get; set; }
     
    }
}

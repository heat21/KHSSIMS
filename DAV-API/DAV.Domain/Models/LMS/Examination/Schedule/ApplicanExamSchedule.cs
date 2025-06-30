using DAV.Domain.Common;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination.Schedule
{
    public class ApplicantExamSchedule:Auditable
    {
        public int ApplicantExamScheduleId { get; set; }
        public int ExamScheduleId { get; set; }
        public int? PaymentOrderId { get; set; }
        public virtual required ExamSchedule ExamSchedule { get; set; } 
        public int ApplicantId { get; set; }
       public int LicenseTypeId { get; set; }
        public virtual required Applicant Applicant { get; set; }
        public string? FullName { get; set; }
        public  ScheduleStatus Status{ get; set; }


    }
    public enum ScheduleStatus
    {
        Open,
        Close,
        Expired
    }
}

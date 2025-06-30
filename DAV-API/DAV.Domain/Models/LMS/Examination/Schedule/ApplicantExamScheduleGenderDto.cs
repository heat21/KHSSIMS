using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto
{
    public class ApplicantExamScheduleGenderDto
    {
        public int ApplicantExamScheduleId { get; set; }
        public int ExamScheduleId { get; set; }
        public int? PaymentOrderId { get; set; }
        public string? FullName { get; set; }
        public int ApplicantId { get; set; }
       public int LicenseTypeId { get; set; }
        public ScheduleStatus Status { get; set; }
        public Gender Gender { get; set; }
    }
}

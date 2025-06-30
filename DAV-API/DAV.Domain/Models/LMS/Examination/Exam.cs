using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System.ComponentModel.DataAnnotations;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination.Schedule;


namespace DAV.Domain.Models.LMS.Examination
{
    public class Exam : Auditable
    {

        public int ExamId { get; set; }
        //  public required string ExamPlace { get; set; }
        public bool IsRequestSent { get; set; }
        public bool IsApproved { get; set; }
        public required DateTime ExamDate { get; set; }
		public decimal Score { get; set; }
        public int Step { get; set; }
        public required TimeOnly ExamStartingTime { get; set; }
        public TimeOnly? ExamEndingTime { get; set; }
        public int ExamDuration { get; set; }
       
        public ExamStatus ExamStatus { get; set; }
        public ThoeryExamType ThoeryExamType { get; set; }
        

        public int ApplicantId { get; set; }
        public int ExamPlaceId { get; set; }
        public int LicenseTypeId { get; set; }

        public int ApplicantExamScheduleId { get; set; }
        public virtual ApplicantExamSchedule ApplicantExamSchedule { get; set;}
        
        public DateTime? RequestDate { get; set; }
        public DateTime? ApprovalDate { get; set; }


    }

 
    public enum ExamStatus
    {
        New,
        Pass,
        Fail
    }
    public enum ThoeryExamType
    {
        
      TrialExam,
      RealExam
    }
  

}

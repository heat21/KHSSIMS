using DAV.Client.Models.LMS.Examination;

namespace DAV.Client.Models.LMS.Examination
{
	public class Exam
	{
		public int ExamId { get; set; }

		public int ExamPlaceId { get; set; }
		public int LicenseTypeId { get; set; }
		public required DateTime ExamDate { get; set; }
		public decimal Score { get; set; }
		public int Step { get; set; }
        public bool IsRequestSent { get; set; }
        public bool IsApproved { get; set; }
        public required TimeOnly ExamStartingTime { get; set; }
		public TimeOnly? ExamEndingTime { get; set; }
		public int ExamDuration { get; set; }

		public ExamStatus ExamStatus { get; set; }
		public ThoeryExamType ThoeryExamType { get; set; }
        public string? FullNames { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int ApplicantId { get; set; }
		public int ApplicantExamScheduleId { get; set; }
	}



}
public class ExamResultSearchDto
{
    public int? ApplicantId { get; set; }
  
    public DateTime? ExamDate { get; set; } 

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
namespace DAV.Client.Models.LMS.Examination
{
	public class ApplicantExamSchedule
	{
		public int ApplicantExamScheduleId { get; set; }
		public int ExamScheduleId { get; set; }
        public int? PaymentOrderId { get; set; }
        public int LicenseTypeId { get; set; }
        public string? FullName { get; set; }
        public int ApplicantId { get; set; }
		public ScheduleStatus Status { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }


    }
	public enum ScheduleStatus
	{
		Open,
		Close
	}
}
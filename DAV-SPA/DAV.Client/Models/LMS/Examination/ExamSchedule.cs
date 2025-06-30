namespace DAV.Client.Models.LMS.Examination
{
    public class ExamSchedule
    {
       public int ExamScheduleId { get; set; }
        public required int ExamDay { get; set; }
        public required int ExamMonth { get; set; }
        public required int ExamYear { get; set; }
        public int? ExaminerTwoId { get; set; }
        public required DateTime ExamDate { get; set; }
        public int ExamPlaceId { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public ExamType ExamType { get; set; }
        public int ExamShiftId { get; set; }
        public int ExaminerId { get; set; }
        public virtual  ExamShift? ExamShift { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }



    }
    public enum ExamType
    {
        Theory,
        Practical
    }
}


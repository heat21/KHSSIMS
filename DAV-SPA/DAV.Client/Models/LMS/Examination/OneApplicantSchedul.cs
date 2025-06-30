namespace DAV.Client.Models.LMS.Examination
{
    public class OneApplicantSchedul
    {
        public int ApplicantId { get; set; }
        public int TrainingCenerId { get; set; }
        public string? FullName { get; set; }
        public int LicenseTypeId { get; set; }
        public ExamType ExamType { get; set; }
        public int LicenseLevelId { get; set; }
        public int ExamSchedulId { get; set; }
        public int ExamShiftId { get; set; }
    }
}

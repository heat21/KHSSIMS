namespace DAV.Client.Models.LMS.Examination
{
    public class ExamSettingCategory
    {
        public int ExamSettingCategoryId { get; set; }

        public required int NumberOfQuestion { get; set; }
        public int QuestionCategoryId { get; set; }
        public int LicenseTypeId { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }

    }
}
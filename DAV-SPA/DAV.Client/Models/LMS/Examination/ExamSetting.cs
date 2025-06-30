namespace DAV.Client.Models.LMS.Examination
{
    public class ExamSetting
    {
		public int ExamSettingId { get; set; }
		public required int PassMark { get; set; }
		public required int NumberOfQuestion { get; set; }
		public required int TimeDurationInMinute { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        //public int LicenseLevelId { get; set; }

    }
}

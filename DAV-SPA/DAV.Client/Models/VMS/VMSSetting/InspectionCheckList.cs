namespace DAV.Client.Models.VMS.VMSSetting
{
    public class InspectionCheckList
    {
        public int InspectionCheckListId { get; set; }
        public decimal RollNumber { get; set; }
        public string InspectionList { get; set; }
        public string? InspectionResultDescription { get; set; }
		public string? InspectionResultLocalLanguageDescription { get; set; }

	}
}

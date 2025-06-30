namespace DAV.Client.Models.VMS.VMSSetting
{
    public class InspectionInstitution
    {
        public int InspectionInstitutionId { get; set; }
        public required string Name { get; set; }
        public required string LocalName { get; set; }
        public required string PhysicalAddress { get; set; }
        public required string PhoneNumber { get; set; }
		public string? CreatedBy { get; set; } = string.Empty;

	}
}

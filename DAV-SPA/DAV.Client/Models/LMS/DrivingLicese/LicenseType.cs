namespace DAV.Client.Models.LMS.DrivingLicese
{
    public class LicenseType
    {


        public int LicenseTypeId { get; set; }
        public int MinAge { get; set; }
        public int? PreRequest { get; set; }
        public int Years { get; set; }
        public required string Name { get; set; }// local language
												 // public int Value { get; set; } // This property is only for client-side filtering
           public int EducationLevelId { get; set; }
	}
}

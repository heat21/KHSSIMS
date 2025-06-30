using DAV.Client.Models.Settings;
using Microsoft.AspNetCore.Components.Forms;
using System.Diagnostics.Metrics;
using System.Reflection;

namespace DAV.Client.Models.GMS
{
    public class InspectorTechnicianRegistration
    {
        public int InspectorTechnicianRegistrationId { get; set; }
        public int InspectorTechnicianRegistrationCode { get; set; }
        public required string FristName { get; set; }
        public required string LocalLanguageFristName { get; set; }
        public string? MiddleName { get; set; }
        public string? LocalLanguageMiddleName { get; set; }
        public required string LastName { get; set; }
        public required string LocalLanguageLastName { get; set; }
        public string? UserName { get; set; }
        public Gender? Gender { get; set; }
        public string? HouseNumber { get; set; }
        public required string PhoneNumber { get; set; }
        //Relationships
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public int KebeleId { get; set; }
        public string? Remark { get; set; }=string.Empty;
        public string? WorkExperience { get; set; }
        public string? KebeleName { get; set; }

        public string? EducationLevel { get; set; }
        public string? LicenseType { get; set; }

        // New relationship: An Inspector can belong to multiple institutions
        public int InspectionInstitutionRegistrationId { get; set; }
        public string? TechnicianFile { get; set; }
		public IBrowserFile File { get; set; }

	}
}


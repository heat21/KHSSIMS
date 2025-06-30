using DAV.Domain.Models.GMS;
using DAV.Domain.Models.Settings;

namespace DAV.Application.Dtos.GMS
{
    public class InspectorTechnicianRegistrationDto
    {
        public int InspectorTechnicianRegistrationId { get; set; }
        public int InspectorTechnicianRegistrationCode { get; set; }
        public required string FristName { get; set; } = string.Empty;
        public required string LocalLanguageFristName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? LocalLanguageMiddleName { get; set; }
        public required string LastName { get; set; } = string.Empty;
        public required string LocalLanguageLastName { get; set; } = string.Empty;

        public Gender Gender { get; set; } = Gender.Male;
        public string? HouseNumber { get; set; }
        public required string PhoneNumber { get; set; } = string.Empty;
        // Relationships
        public int CountryId { get; set; }
        
        public int RegionId { get; set; }
    
        public int ZoneId { get; set; }
        
        public int WeredaId { get; set; }
        public string? KebeleName { get; set; }


        public string? Remark { get; set; }
        public string? WorkExperience { get; set; }
        public string? EducationLevel { get; set; }
        public string? LicenseType { get; set; }

        // New relationship: An Inspector can belong to multiple institutions
        public int InspectionInstitutionRegistrationId { get; set; }
        public string? TechnicianFile { get; set; }

        //public  InspectionInstitutionRegistrationDto InspectionInstitutionRegistration { get; set; }
    }
}

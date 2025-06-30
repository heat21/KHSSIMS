using System;
using DAV.Domain.Models.VMS;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.Settings;
namespace DAV.Application.Dtos.VMS
{
    public class InspectorRegistrationDto
    {
        public int InspectorRegistrationId { get; set; }
        public int InspectorRegistrationCode { get; set; }
        public required string FristName { get; set; }
        public required string LocalLanguageFristName { get; set; }
        public string? MiddleName { get; set; }
        public string? LocalLanguageMiddleName { get; set; }
        public required string LastName { get; set; }
        public required string LocalLanguageLastName { get; set; }
        public string? UserName { get; set; }
        public Gender Gender { get; set; }
        public string? HouseNumber { get; set; }
        public required string PhoneNumber { get; set; }
        //Relationships
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public int KebeleId { get; set; }
        public string? Remark { get; set; }
        public string? KebeleName { get; set; }
        //public int InspectionInstitutionRegistrationId { get; set; }
        //public  InspectionInstitutionRegistrationDto InspectionInstitutionRegistration { get; set; }
    }
}

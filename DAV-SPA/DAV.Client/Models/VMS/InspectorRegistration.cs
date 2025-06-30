using System.ComponentModel.DataAnnotations;
using Models.Settings;
using DAV.Client.Models.Settings;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Diagnostics.Metrics;
using System.Reflection;



namespace Models.VMS
{
    public class InspectorRegistration
    {
        public int InspectorRegistrationId { get; set; }
        public int InspectorRegistrationCode { get; set; }
        public required string FristName { get; set; }= string.Empty;
        public required string LocalLanguageFristName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? LocalLanguageMiddleName { get; set; }
        public required string LastName { get; set; }=string.Empty;
        public required string LocalLanguageLastName { get; set; }=string.Empty ;
        public string? UserName { get; set; }
        public Gender? Gender { get; set; }
        public string? HouseNumber { get; set; }
        [RegularExpression(pattern: "^(?:\\+251|0)\\d{9}$", ErrorMessage = "Please provide valid phone number")]
        public string? PhoneNumber { get; set; } = string.Empty;
       
        public string? KebeleName { get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public int KebeleId { get; set; }
        public string? Remark { get; set; } = string.Empty;


    }
}


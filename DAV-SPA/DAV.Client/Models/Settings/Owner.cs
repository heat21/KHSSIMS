
using Models.VMS;
using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.Settings

{
    public class Owner// Company or Individual
    {
        public int OwnerId { get; set; }
        public string? FristName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? LocalLanguageFristName { get; set; }
        public string? LocalLanguageMiddleName { get; set; }
        public string? LocalLanguageLastName { get; set; }
        public string? Profession { get; set; }
        public Gender? Gender { get; set; }
        public string? HouseNumber { get; set; }
        [RegularExpression(pattern: "^(?:\\+251|0)\\d{9}$", ErrorMessage = "Please provide valid phone number")]
        public  string? PhoneNumber { get; set; } = string.Empty;
        public string? SecondaryPhoneNumber { get; set; }
        [RegularExpression(pattern: "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "Please provide valid email")]
        [DataType(DataType.EmailAddress)]

        public string? EmailAddress { get; set; } = string.Empty;
        public bool? IsActive { get; set; }

        public OwnerType? OwnerType { get; set; }
        public string? GroupName { get; set; }
        public string? GroupLocalName { get; set; }
        public string? OrganizationName { get; set; }
        public string? OrganizationLocalName { get; set; }
        public string? POBox { get; set; }
        public string? Website { get; set; }
        public string? Fax { get; set; }
        public string? BrandName { get; set; }
        [RegularExpression(@"^\d{10}$", ErrorMessage = "TIN Number must be exactly 10 digits.")]

        public string? TinNo { get; set; }
        public string? Remark { get; set; }
        public string? OwnerPhoto { get; set; }
        public string? KebeleName { get; set; }
        public string? GovernmentBodyOwnerName { get; set; }
        public string? GovernmentBodyOwnerLocalName { get; set; }

        public string? ServiceNumber { get; set; }
        public int CountryId { get; set; }
        public Country Country { get; set; }
        public int RegionId { get; set; }
        public Region Region { get; set; }
        public int ZoneId { get; set; }
        public Zone Zone { get; set; }
        public int WeredaId { get; set; }
        public Wereda Wereda { get; set; }
        public int? KebeleId { get; set; }
        public Kebele Kebele { get; set; }
        public int VehicleRegistrationId { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        public bool IsOwnerChangining { get; set; }
        public string? FullName { get; set; }

    }
    public enum OwnerType
    {
        Individual,
        Company,
        Government,
        Group
    }
    
    public class VehicleRegistrationSearchsDto
    {
        public int? VehicleRegistrationId { get; set; }
        public string? ChassisNumber { get; set; }
        public string? EngineNumber { get; set; }
        public DateTime? EntryDate { get; set; }
        public string? FristName { get; set; }
        public string? LocalLanguageFristName { get; set; }
        public string? KebeleName { get; set; }
        public string? FullName { get; set; }



        // Add other search parameters as needed
    }
}
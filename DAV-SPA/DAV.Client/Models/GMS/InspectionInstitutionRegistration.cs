using DAV.Client.Models.Common;
using System.ComponentModel.DataAnnotations;

public class InspectionInstitutionRegistration 
{
    public int InspectionInstitutionRegistrationId { get; set; }
    public required string InspectionInstitutionName { get; set; } = string.Empty;
    public required string LocalLanguageInspectionInstitutionName { get; set; } = string.Empty;
    public string? POBox { get; set; }
    public string? Website { get; set; }
    [RegularExpression(pattern: "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "Please provide valid email")]
    [DataType(DataType.EmailAddress)]
    public string? EmailAddress { get; set; } = string.Empty;
    [RegularExpression(pattern: "^(?:\\+251|0)\\d{9}$", ErrorMessage = "Please provide valid phone number")]
    public string? PhoneNumber1 { get; set; } = string.Empty;
    public string? SecondaryPhoneNumber { get; set; }
    public string? Fax { get; set; }
    public string? BrandName { get; set; }
    [RegularExpression(@"^\d{10}$", ErrorMessage = "TIN Number must be exactly 10 digits.")]
    public string? TinNo { get; set; }
    public string? Remark { get; set; }
    public bool? IsApproved { get; set; }
    public required string GarageType { get; set; } = string.Empty;
    public required int Material { get; set; }
    public required int ManPower { get; set; }
    public required int AreaofWork { get; set; }
    public int? PointFrom100 { get; set; }
    public int? LetterHeaderId { get; set; }
    public string? GarageFile { get; set; }
    public int CountryId { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime InspectionDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public string? CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; } = string.Empty;

    public int RegionId { get; set; }

    public int ZoneId { get; set; }

    public int WeredaId { get; set; }
    public string? KebeleName { get; set; }
    // New relationship: Multiple InspectorTechnicians can be selected

}

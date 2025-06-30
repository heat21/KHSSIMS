using System.ComponentModel.DataAnnotations;

public class AnnualInspection
{
    [Key]
    public int AnnualInspectionId { get; set; }

    [Required]
    public DateTime InspectionDate { get; set; } = DateTime.Now;

    public DateTime? PreviousInspectionDate { get; set; }

    public string VerifiedLoadSize { get; set; }

    public bool? IsActive { get; set; }

    public int? MajorId { get; set; }

    public int? PlateNumberIssuanceId { get; set; }

    [Required]
    public int VehicleRegistrationId { get; set; }

    public int? VehicleTypeId { get; set; }

    [Required]
    public int ServiceTypeId { get; set; }

    public int? VehiclePlateCategoryId { get; set; }

    [Required]
    public int VehicleInspectionId { get; set; }

    public int InspectionTechnicianId { get; set; }

    public int InspectionInstitutionId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Day must be zero or greater.")]
    public int AnnualInspectioDay { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Month must be zero or greater.")]
    public int AnnualInspectioMonth { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Year must be zero or greater.")]
    public int AnnualInspectioYear { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Day must be zero or greater.")]
    public int? PerviousInspectioDay { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Month must be zero or greater.")]
    public int? PerviousInspectioMonth { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Year must be zero or greater.")]
    public int? PerviousInspectioYear { get; set; }
	public DateTime? CreatedDate { get; set; }

	public string? CreatedBy { get; set; } = string.Empty;
}

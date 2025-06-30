using System.ComponentModel.DataAnnotations;
using DAV.Client.Models.Settings;
namespace Models.VMS
{
    public class VehiclePriceEstimation
    {
        public int VehiclePriceEstimationId { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid load size.")]
        public decimal LoadSize { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "Please enter a valid load amount.")]
        public int LoadAmount { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid custom duty payment order price.")]
        public decimal CustomDutyPaymentOrderPrice { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid SGS price.")]
        public decimal SGS { get; set; } = 0;

        [Required(ErrorMessage = "Please enter an estimation date.")]
        public DateTime EstimationDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Price offered is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid price offered.")]
        public decimal PriceOffered { get; set; } = 0;
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid initial price.")]
        public decimal InitialPrice { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid selling estimated price.")]
        public decimal SellingEstimatedPrice { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid last estimation price.")]
        public decimal LastEstimationPrice { get; set; } = 0;

        public bool IsItForCustomAuthority { get; set; } = false;
        public bool IsItForCourts { get; set; } = false;
        public string? ReportType { get; set; } = string.Empty;
        public string? CustomAuthorityLetterDate { get; set; } = string.Empty;
        public string? CustomAuthorityLetterNumber { get; set; } = string.Empty;
        public bool IsItFroFederal { get; set; } = false;

        public bool IsResultIGiven { get; set; } = false;

        public string? LetterNumber { get; set; }

        // Relationships
        [Required(ErrorMessage = "Please select a price estimation reason.")]
        public int VehiclePriceEstimationReasonId { get; set; }

        [Required(ErrorMessage = "Please select an inflation adjustment.")]
        public int InflationAdjustmentId { get; set; }

        [Required(ErrorMessage = "Please select a depreciation adjustment.")]
        public int DepreciationAdjustmentId { get; set; }

        [Required(ErrorMessage = "Please select a service type.")]
        public int ServiceTypeId { get; set; }

        [Required(ErrorMessage = "Please select a country of origin.")]
        public int CountryMadeId { get; set; }

        [Required(ErrorMessage = "Please select a manufacturer.")]
        public int CompanyMadeId { get; set; }

        [Required(ErrorMessage = "Please select a vehicle inspection.")]
        public int VehicleInspectionId { get; set; }

        [Required(ErrorMessage = "Please select a vehicle ownership certificate.")]
        public int VehicleOwnershipCertificateId { get; set; }

        public int? VehicleRegistrationId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }

        // Additional properties with default initialization
        public int? LetterHeaderId { get; set; } = 0;
        public int? CountryId { get; set; } = 0;
        public int? RegionId { get; set; } = 0;
        public int? ZoneId { get; set; } = 0;
        public int? WeredaId { get; set; } = 0;
        public int? KebeleId { get; set; } = 0;
        public int? BodyTypeId { get; set; } = 0;

        public string? CreatedBy { get; set; } = string.Empty;

        public int? VehicleTypeId { get; set; } = 0;

        public string? BuyerFullName { get; set; } = string.Empty;
        public string? ContractorFullName { get; set; } = string.Empty;

        // Contractor and Buyer Details
        public int? ContractorRegionId { get; set; } = 0;
        public int? ContractorZoneId { get; set; } = 0;
        public int? ContractorWeredaId { get; set; } = 0;
        public string? ContractorKebele { get; set; } = string.Empty;

        public int? BuyerRegionId { get; set; } = 0;
        public int? BuyerZoneId { get; set; } = 0;
        public int? BuyerWeredaId { get; set; } = 0;
        public string? BuyerKebele { get; set; } = string.Empty;

        public int? CommittePoint { get; set; } = 0;
        public int? OwnerId { get; set; } = 0;
        public string? CreatedByFullName { get; set; } = string.Empty;
        public int VehicleOwnershipTransferId { get; set; }

        public string? FristName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? LocalLanguageFristName { get; set; }
        public string? LocalLanguageMiddleName { get; set; }
        public string? LocalLanguageLastName { get; set; }
        public string? Profession { get; set; }
        public Gender? Gender { get; set; }
        public string? OwnerPhoto { get; set; }

        public string? HouseNumber { get; set; }
        [RegularExpression(pattern: "^(?:\\+251|0)\\d{9}$", ErrorMessage = "Please provide valid phone number")]
        public string PhoneNumber { get; set; }
        public string? SecondaryPhoneNumber { get; set; }
        [RegularExpression(pattern: "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "Please provide valid email")]
        [DataType(DataType.EmailAddress)]

        public string EmailAddress { get; set; }
        public bool IsVerified { get; set; }
        public OwnerTypess OwnerTypess { get; set; }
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
        public string? GovernmentBodyOwnerName { get; set; }
        public string? GovernmentBodyOwnerLocalName { get; set; }
        public string? ServiceNumber { get; set; }
        //Relationships


        //public virtual required VehicleRegistration VehicleRegistrations { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        public string? PaymentLetterNumber { get; set; }
        public DateTime? PaymentDtae { get; set; }
        public bool IsTaxiPaid { get; set; } = false;


    }
    public enum OwnerTypess
    {
        Individual,
        Company,
        Government,
        Group
    }

}

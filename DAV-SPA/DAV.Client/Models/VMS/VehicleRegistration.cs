using DAV.Client.Models.VMS.VMSSetting;
using DAV.Client.Models.VMS;
using System.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization;
namespace Models.VMS
{
    public class VehicleRegistration
    {
        public int VehicleRegistrationId { get; set; }
        public VehicleSourceType VehicleSourceType { get; set; } = VehicleSourceType.Declaration;
        // Other properties...
        public string? ServiceNumber { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9]*$")]
        public string? RegistrationNumber { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DeclarationDate { get; set; } 
        public string? DeclarationNumber { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EntryDate { get; set; } = DateTime.Now;
        [Range(0, double.MaxValue, ErrorMessage = "Tax Payment Order Price must be greater than or equal to 0.")]
        public decimal? TaxPaymentOrderPrice { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than or equal to 0.")]
        public int? Quantity { get; set; } = 1;
        public int? Percentage { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Custom Duty Price must be greater than or equal to 0.")]
        public decimal CustomDutyPrice { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "SurTax must be greater than or equal to 0.")]
        public decimal SurTax { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Declaration VAT must be greater than or equal to 0.")]
        public decimal? DeclarationValueAddedTax { get; set; }
        //[Required(ErrorMessage = "Bill Of Lading Number is required.")]
        public int ExamPlaceId { get; set; }
        public string? BillOfLadingNumber { get; set; }// string or int?????
        //[Required(ErrorMessage = "Declaration Removal Number is required.")]
        public string? DeclarationRemovalNumber { get; set; }// string or int?????
        [Range(0, double.MaxValue, ErrorMessage = "Tax Payment Order Price must be greater than or equal to 0.")]
        public decimal? InvoicePrice { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Invoice VAT must be greater than or equal to 0.")]
        public decimal? InvoiceValueAddedTax { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? InvoiceDate { get; set; } 
        public required string ChassisNumber { get; set; }=string.Empty;
        public required string EngineNumber { get; set; } = string.Empty;
        [Range(0, double.MaxValue, ErrorMessage = "Tax Auction Price must be greater than or equal to 0.")]
        public decimal? AuctionPrice { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? AuctionDate { get; set; } = DateTime.Now;
        [Range(0, double.MaxValue, ErrorMessage = "Tax Auction Stamp Duty must be greater than or equal to 0.")]
        public decimal? AuctionStampDuty { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Tax Stamp Duty Price must be greater than or equal to 0.")]
        public decimal? StampDutyPrice { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Tax Starting Price must be greater than or equal to 0.")]
        public decimal? StartingPrice { get; set; }
        public bool DutyFree { get; set; }
        public bool StampDuty { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{yyyy}", ApplyFormatInEditMode = true)]
        public string? ManufactureYear { get; set; }
        public string? BodyManufacturer { get; set; }
        public string? ChasisManufacturer { get; set; }
        public string? BodyColor { get; set; }
        public string? VehiclePhoto { get; set; }

        public int? CompanyMadeId { get; set; }
        public int? CountryMadeId { get; set; }
        public int? ServiceTypeId { get; set; }
        public int VehicleModelId { get; set; }
        public int? OwnerId { get; set; }
        public int? MajorId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
        public int? LetterHeaderId { get; set; } = 1;
        public string? PropertyChange { get; set; }
        public string? OldPlateNumber { get; set; }
        public bool IsItTrailer { get; set; }
        public decimal? IntialPrice { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        //public bool IsItTrailer { get; set; }
        //public decimal? IntialPrice { get; set; }
        public string? TransferFrom { get; set; }
        public string? TransferTo { get; set; }
        public DateTime? TransferedDate { get; set; }
        public string? TransferedReason { get; set; }
        public bool? IsActive { get; set; } = true;
        public bool? IsTransfered { get; set; } = false;
        public bool? IsInjucted { get; set; } = false;
        public int? CountryId { get; set; } = 0;
        public int? RegionId { get; set; } = 0;
        public int? ZoneId { get; set; } = 0;
        public int? WeredaId { get; set; } = 0;
        public int? KebeleId { get; set; } = 0;
        public DateTime? returnDate { get; set; }
        public DateTime? DeactivatedDate { get; set; }
        public bool IsDeactivated { get; set; } = false;
        public string? ReseanForDeactivate { get; set; }
        public string? ReseanForAeactivate { get; set; }
        public DateTime? ActivatedDate { get; set; }
        public bool IsActivated { get; set; } = false;
      
		public string? PlaceWhereItWas { get; set; }

        public int? InvoiceDay { get; set; }

        public int? InvoiceMonth { get; set; }

        public int? InvoiceYear { get; set; }

        public int? DeclarationDay { get; set; }

        public int? DeclarationMonth { get; set; }

        public int? DeclarationYear { get; set; }
        public bool IsElectricVehicle { get; set; } = false;
        public bool IsItReturnByChangePlate { get; set; } = false;
        public string? TransferWorkedBy { get; set; }
        public string? DeactivateWorkedBy { get; set; }



    }
    public enum VehicleSourceType
    {
        Declaration,
        Invoice,
        Auction,
        Transfer

    }
    public class VehicleRegistrationSearchDto
    {
        public int? VehicleRegistrationId { get; set; }
        public string? ChassisNumber { get; set; }
        public string? CreatedBy { get; set; }
        public string? EngineNumber { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? InspectionDate { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? PlateNumber { get; set; }
        public string? CreatedBY { get; set; }
        public string? FullName { get; set; }
        public string? FullPlateNumber { get; set; }
        public string? OldPlateNumber { get; set; }
        public string? MajorCode { get; set; }
        public string? PhoneNumber { get; set; }
       
        public string? FristName { get; set; }
        public string? LocalLanguageFristName { get; set; }
        public string? KebeleName { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 1000000;

        // Add other search parameters as needed
    }
    public class VehicleTransfer
    {
		public string? TransferFrom { get; set; }
		public string? TransferTo { get; set; }
		public DateTime? TransferedDate { get; set; }
		public string? TransferedReason { get; set; }
		public bool? IsTransfered { get; set; } = false;
		public int? CountryId { get; set; } = 0;
		public int? RegionId { get; set; } = 0;
		public int? ZoneId { get; set; } = 0;
		public int? WeredaId { get; set; } = 0;
        public string? TransferWorkedBy { get; set; }


    }
    public class VehicleDeactivate
    {
        public DateTime? DeactivatedDate { get; set; }
        public bool IsDeactivated { get; set; } = false;
        public string? ReseanForDeactivate { get; set; }

		public int? CountryId { get; set; } = 0;
		public int? RegionId { get; set; } = 0;
		public int? ZoneId { get; set; } = 0;
		public int? WeredaId { get; set; } = 0;
        public string? DeactivateWorkedBy { get; set; }


    }
}

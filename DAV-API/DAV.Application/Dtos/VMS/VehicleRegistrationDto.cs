using System.ComponentModel.DataAnnotations;

namespace DAV.Application.Dtos.VMS
{
    public class VehicleRegistrationDto : AuditableDto
    {
        public int VehicleRegistrationId { get; set; }
        public VehicleSourceType VehicleSourceType { get; set; }
        public required string ServiceNumber { get; set; } = string.Empty;
        public string? RegistrationNumber { get; set; }
        public DateTime? DeclarationDate { get; set; } = DateTime.Now;
        public string? DeclarationNumber { get; set; }
        public DateTime? EntryDate { get; set; } = DateTime.Now;
        public decimal? TaxPaymentOrderPrice { get; set; } = 0;
        public int? Quantity { get; set; }
        public int? Percentage { get; set; }
        public decimal? CustomDutyPrice { get; set; }
        public decimal? SurTax { get; set; }
        public decimal? DeclarationValueAddedTax { get; set; }
        public  string? BillOfLadingNumber { get; set; }  // Consider if string or int
        public string? DeclarationRemovalNumber { get; set; }  // Consider if string or int
        public decimal? InvoicePrice { get; set; }
        public decimal? InvoiceValueAddedTax { get; set; }
        public DateTime? InvoiceDate { get; set; } = DateTime.Now;
        public required string ChassisNumber { get; set; } = string.Empty;
        public required string EngineNumber { get; set; } = string.Empty;
        public decimal? AuctionPrice { get; set; }
        public DateTime? AuctionDate { get; set; } = DateTime.Now;
        public decimal? AuctionStampDuty { get; set; }
        public decimal StampDutyPrice { get; set; }
        public decimal? StartingPrice { get; set; }
        public bool? DutyFree { get; set; }
        public bool? StampDuty { get; set; }
        public string? ManufactureYear { get; set; }
        public string? BodyManufacturer { get; set; }
        public string? ChassisManufacturer { get; set; }
        public string? BodyColor { get; set; }
        public string? VehiclePhoto { get; set; }
        public string? OldPlateNumber { get; set; }
        public bool IsItTrailer { get; set; } = false;
        public decimal? InitialPrice { get; set; }
        public int? CompanyMadeId { get; set; }
        public int? CountryMadeId { get; set; }
        public int? ServiceTypeId { get; set; }
        public int? VehicleModelId { get; set; }
        public int ExamPlaceId { get; set; }
        public int? OwnerId { get; set; }
        public int? MajorId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
        public int? LetterHeaderId { get; set; }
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
		public string? PlaceWhereItWas  { get; set; }
        public DateTime? DeactivatedDate { get; set; }
        public bool IsDeactivated { get; set; } = false;
        public string? ReseanForDeactivate { get; set; }
        public DateTime? ActivatedDate { get; set; }
        public bool IsActivated { get; set; } = false;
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



        //    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //    {
        //        if (!IsItTrailer.GetValueOrDefault() && string.IsNullOrEmpty(EngineNumber))
        //        {
        //            yield return new ValidationResult(
        //                "Engine Number is required for non-trailers.",
        //                new[] { nameof(EngineNumber) }
        //            );
        //        }
        //    }
    }

    public enum VehicleSourceType
    {
        Declaration,
        Invoice,
        Auction,
        Transfer
    }
}

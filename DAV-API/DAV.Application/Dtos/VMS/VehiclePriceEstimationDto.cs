using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Models.Settings;
using DAV.Application.Dtos.Settings;

namespace DAV.Application.Dtos.VMS
{
    public class VehiclePriceEstimationDto :AuditableDto
    {

        public int VehiclePriceEstimationId { get; set; }
        public decimal LoadSize { get; set; }
        public int LoadAmount { get; set; } //people
        public decimal CustomDutyPaymentOrderPrice { get; set; }
        public decimal SGS { get; set; }
        public DateTime EstimationDate { get; set; } = DateTime.Now;
        public decimal PriceOffered { get; set; } // by seller and buyer????????????
        public decimal InitialPrice { get; set; }
        public decimal SellingEstimatedPrice { get; set; }
        public decimal LastEstimationPrice { get; set; }
        public required string ReportType { get; set; }
        public bool IsResultIGiven { get; set; }
        public bool IsItForCustomAuthority { get; set; } = false;

        public string? LetterNumber { get; set; }
        public int? OwnerId { get; set; } = 0;
        public string? CreatedByFullName { get; set; } = string.Empty;

        //Relationship
        public int? VehiclePriceEstimationReasonId { get; set; }
        public int? InflationAdjustmentId { get; set; }

        public int? DepreciationAdjustmentId { get; set; }

        public int? ServiceTypeId { get; set; }

        public int? CountryMadeId { get; set; }

        public int? CompanyMadeId { get; set; }
        public int? VehicleInspectionId { get; set; }

        public int? VehicleOwnershipCertificateId { get; set; }
        public int? VehicleRegistrationId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }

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

        public int? ContractorRegionId { get; set; } = 0;
        public int? ContractorZoneId { get; set; } = 0;

        public int? ContractorWeredaId { get; set; } = 0;
        public string? ContractorKebele { get; set; } = string.Empty;

        public int? BuyerRegionId { get; set; } = 0;
        public int? BuyerZoneId { get; set; } = 0;

        public int? BuyerWeredaId { get; set; } = 0;
        public string? BuyerKebele { get; set; } = string.Empty;
        public int? CommittePoint { get; set; } = 0;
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
        public string? PhoneNumber { get; set; }
        public string? SecondaryPhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
       // public bool IsVerified { get; set; }
        public OwnerTypess OwnerTypess { get; set; }
        public string? GroupName { get; set; }
        public string? GroupLocalName { get; set; }
        public string? OrganizationName { get; set; }
        public string? OrganizationLocalName { get; set; }
        public string? POBox { get; set; }
        public string? Website { get; set; }
        public string? Fax { get; set; }
        public string? BrandName { get; set; }
        public string? TinNo { get; set; }
        public string? Remark { get; set; }
        public string? GovernmentBodyOwnerName { get; set; }
        public string? GovernmentBodyOwnerLocalName { get; set; }
        public string? ServiceNumber { get; set; }
        //Relationships

        public string? CustomAuthorityLetterDate { get; set; } = string.Empty;
        public string? CustomAuthorityLetterNumber { get; set; } = string.Empty;
		public bool IsItForCourts { get; set; } = false;
        public bool IsItFroFederal { get; set; } = false;
        public string? PaymentLetterNumber { get; set; }
        public DateTime? PaymentDtae { get; set; }
        public bool IsTaxiPaid { get; set; } = false;


        //public OwnerDto? Owner { get; set; }

    }

    public enum OwnerTypess
    {
        Individual,
        Company,
        Government,
        Group
    }

}


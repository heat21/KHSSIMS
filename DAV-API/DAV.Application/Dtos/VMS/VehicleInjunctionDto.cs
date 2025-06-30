using DAV.Domain.Models.VMS;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAV.Application.Dtos.VMS
{
    public class VehicleInjunctionDto :AuditableDto
    {
        public int VehicleInjunctionId { get; set; }
        public InjunctionStatus? InjunctionStatus { get; set; }
        public DateTime? InjunctionDate { get; set; }
        public DateTime? InjunctionLetterReceptionDate { get; set; }
        public string? InjunctionReferenceNumber { get; set; }
        public string? InjunctionLetterNumber { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Injunction Amount must be a positive number.")]
        public decimal? InjunctionAmount { get; set; }

        public bool? IsInjunctionApproved { get; set; }=false;
        public string? InjunctionApprovedBy { get; set; }

        public DateTime? InjunctionLiftedDate { get; set; }
        public DateTime? InjunctionLiftedReceivedDate { get; set; }
        public string? InjunctionLiftedReferenceNumber { get; set; }
        public string? InjunctionLiftedReceivedBy { get; set; }
        public decimal? InjunctionLiftedAmount { get; set; }

        public string? InjunctionDuration { get; set; }
        public string? InjunctionRemark { get; set; }
        public string? InjunctionLiftingRemark { get; set; }
        public string? InjunctionLiftedApprovedBy { get; set; }
        public bool? IsInjunctionLiftedApprovedBy { get; set; } = false;
        public string? Appendix { get; set; }
        public decimal? VehiclePrice { get; set; }
        public  string? ServiceNumber { get; set; }
        public int? VehicleOwnershipCertificateId { get; set; }
        public int? VehicleInjunctionReasonId { get; set; }
        public int VehicleRegistrationId { get; set; }
        public int? ThirdPartyRegistrationId { get; set; }
        public int? MajorId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
        public int? LetterHeaderId { get; set; }
        public int? OwnerId { get; set; }
		public int ThirdPartyCategoryId { get; set; }
		public int? InjunctionDay { get; set; }

		public int? InjunctionMonth { get; set; }

		public int? InjunctionYear { get; set; }

		public int? InjunctionLiftedDay { get; set; }

		public int? InjunctionLiftedMonth { get; set; }

		public int? InjunctionLiftedYear { get; set; }
        public int? InjunctionLetterReceptioneDay { get; set; }

        public int? InjunctionLetterReceptionMonth { get; set; }

        public int? InjunctionLetterReceptionYear { get; set; }
        public int? VehicleTypeId { get; set; }
        public string? CreatedByFullName { get; set; } = string.Empty;
        public int? InjunctionLiftedReceivedDay { get; set; }
        public int? InjunctionLiftedReceivedMonth { get; set; }
        public int? InjunctionLiftedReceivedYear { get; set; }
    }



    public enum InjunctionStatus
    {
        Injunction,
        InjunctionLifted
    }
}

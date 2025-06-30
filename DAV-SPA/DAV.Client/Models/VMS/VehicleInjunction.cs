using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models.VMS
{
    public class VehicleInjunction
    {
        
            public int VehicleInjunctionId { get; set; }
            public InjunctionStatus? InjunctionStatus { get; set; }
            public DateTime? InjunctionDate { get; set; }
            public DateTime? InjunctionLetterReceptionDate { get; set; } 
        public string? InjunctionReferenceNumber { get; set; }
            public string? InjunctionLetterNumber { get; set; }
            [Range(0, double.MaxValue, ErrorMessage = "Injunction Amount must be a positive number.")]
            public decimal? InjunctionAmount { get; set; }
            public bool IsInjunctionApproved { get; set; }=false;
            public string? InjunctionApprovedBy { get; set; }
        public DateTime? InjunctionLiftedDate { get; set; } 
            public DateTime? InjunctionLiftedReceivedDate { get; set; }
        public int? InjunctionLiftedDay { get; set; }
        public int? InjunctionLiftedMonth { get; set; }
        public int? InjunctionLiftedYear { get; set; }
        public int? InjunctionLiftedReceivedDay { get; set; }
        public int? InjunctionLiftedReceivedMonth { get; set; }
        public int? InjunctionLiftedReceivedYear { get; set; }

        public string? InjunctionLiftedReferenceNumber { get; set; }
            public string? InjunctionLiftedReceivedBy { get; set; }
            public string? InjunctionDuration { get; set; }
            public string? InjunctionRemark { get; set; }
            public string? InjunctionLiftingRemark { get; set; }
            public string? InjunctionLiftedApprovedBy { get; set; }
            public bool IsInjunctionLiftedApprovedBy { get; set; }
            public string? Appendix { get; set; }
            public decimal? InjunctionLiftedAmount { get; set; }
            public int VehicleOwnershipCertificateId { get; set; }
            public int? VehicleInjunctionReasonId { get; set; } 
            public int VehicleRegistrationId { get; set; }= 0;
            public int? ThirdPartyRegistrationId { get; set; }
        public int? MajorId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
        // public decimal? VehiclePrice { get; set; }
        public string? ServiceNumber { get; set; }
        public int? LetterHeaderId { get; set; } = 1;
        public int? OwnerId { get; set; }
		public int ThirdPartyCategoryId { get; set; }
		[Range(0, int.MaxValue, ErrorMessage = "Day must be zero or greater.")]
		public int InjunctionDay { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? CreatedByFullName { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; } 

        [Range(0, int.MaxValue, ErrorMessage = "Month must be zero or greater.")]
		public int InjunctionMonth { get; set; }

		[Range(0, int.MaxValue, ErrorMessage = "Year must be zero or greater.")]
		public int InjunctionYear { get; set; }
        
		//[Range(0, int.MaxValue, ErrorMessage = "Day must be zero or greater.")]
		//public int InjunctionLiftedDay { get; set; }

		//[Range(0, int.MaxValue, ErrorMessage = "Month must be zero or greater.")]
		//public int InjunctionLiftedMonth { get; set; }

		//[Range(0, int.MaxValue, ErrorMessage = "Year must be zero or greater.")]
		//public int InjunctionLiftedYear { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Day must be zero or greater.")]
        public int InjunctionLetterReceptioneDay { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Month must be zero or greater.")]
        public int InjunctionLetterReceptionMonth { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Year must be zero or greater.")]
        public int InjunctionLetterReceptionYear { get; set; }

    }

	public enum InjunctionStatus
    {
        Injuction,
        InjuctionLifted
    }
}

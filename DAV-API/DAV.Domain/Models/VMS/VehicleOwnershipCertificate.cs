using DAV.Domain.Common;
using DAV.Domain.Models.Settings;

namespace DAV.Domain.Models.VMS
{
	public class VehicleOwnershipCertificate : Auditable
	{
		public int VehicleOwnershipCertificateId { get; set; }
		public required string OwnershipNumber { get; set; } = string.Empty;//Libre Number//how to generate Libre Number
		public string? OrderNumber {  get; set; }  
		public DateTime IssueDate { get; set; }

        public int? MajorId { get; set; }
        public int? PlateNumberIssuanceId { get; set; }
        public int? VehicleTypeId { get; set; }
        public int ServiceTypeId { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
        public int? OwnerId { get; set; }
        public int? VehicleRegistrationId { get; set; }
        public int? VehicleModelId { get; set; }
        public int VehicleInspectionId { get; set; }
        public int? CountryMadeId { get; set; }
        //public virtual required VehicleRegistration VehicleRegistration { get; set; }// Navigation property for VehicleRegistration		
        public int? LetterHeaderId { get; set; }
        public int? CountryId { get; set; }
        public virtual Country? Country { get; set; }
        public int? RegionId { get; set; }
        public virtual Region? Region { get; set; }
        public int? ZoneId { get; set; }
        public virtual Zone? Zone { get; set; }
        public int? WeredaId { get; set; }
        public virtual Wereda? Wereda { get; set; }
        public int? KebeleId { get; set; }
        public virtual Kebele? Kebele { get; set; }
        public int BodyTypeId { get; set; }

        public string? ServiceNumber { get; set; }
        public bool IsPrintApproved { get; set; }
        public bool IsCertificateLost { get; set; }
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }




    }
    

}
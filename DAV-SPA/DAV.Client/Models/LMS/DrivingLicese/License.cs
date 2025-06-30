using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Client.Models.LMS.ApplicantRegistration;
using DAV.Client.Models.LMS.DrivingLicese;
using System.Security.AccessControl;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Client.Models.Settings;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DAV.Domain.Models.LMS.DrivingLicense
{
	public class License 
	{
		public int LicenseId { get; set; }
        //[JsonPropertyName("firstName")]
        public required string FirstName { get; set; }
        //[JsonPropertyName("firstNameEnglish")]
        public required string FirstNameEnglish { get; set; } = "-";
        //[JsonPropertyName("middleName")]
        public required string MiddleName { get; set; }
        //[JsonPropertyName("middleNameEnglish")]
        public required string MiddleNameEnglish { get; set; } = "-";
        //[JsonPropertyName("middleNameEnglish")]
        public required string LastName { get; set; } 
        //[JsonPropertyName("phoneNumber")]
        public required string PhoneNumber { get; set; }
        //[JsonPropertyName("middleNameEnglish")]
        public required string Email { get; set; } = "-";
       
        public required string LastNameEnglish { get; set; } = "-";

        public required DateTime BirthDate { get; set; }
		public int BirthDay { get; set; }
		public int BirthMonth { get; set; }
		public int BirthYear { get; set; }
        [JsonPropertyName("licenseNumber")]
        public required string LicenseNumber { get; set; }
		public string? Photo { get; set; }
		public Gender Gender { get; set; }
		public int CountryId { get; set; }
		public int RegionId { get; set; }
		public int ZoneId { get; set; }
		public int WeredaId { get; set; }
		public int? KebeleId { get; set; }
		public string? KebeleName { get; set; }
		public string? HouseNumber { get; set; }
       
        public required string SupplierPlace { get; set; }
		public DateTime IssueDate { get; set; }
        [Range(0, 30)]

        public int IssueDay { get; set; }
        [Range(0, 13)]
        public int IssueMonth { get; set; }
        
        public int IssueYear { get; set; }
        [Range(0, 30)]
        public int ExpirationDay { get; set; }
        [Range(0, 13)]
        public int ExpirationMonth { get; set; }
        [Range(2000, 2550)]
        public int ExpirationYear { get; set; }

		public DateTime? ExpirationDate { get; set; }
        // use local language
        //about transfer License
        public BloodType Blood { get; set; }
        public string? TransferFrom { get; set; }
		public string? TransferTo { get; set; }
        public RegistrationType RegistrationType { get; set; }
        public DateTime? TransferedDate { get; set; }
        public DateTime? returnDate { get; set; }
        [Range(1, 30)]
        public int? TransferedsDay { get; set; }
        [Range(1, 13)]
        public int? TransferedsMonth { get; set; }
        [Range(2017, 2250)]
        public int? TransferedsYear { get; set; }
        public DateTime? TransferedDay { get; set; }
        public DateTime? TransferedMonth { get; set; }
        public DateTime? TransferedYear { get; set; }
        public string? TransferedReason { get; set; }
        public bool? IsActive { get; set; } = true;
        public bool? IsTransfered { get; set; } = false;
        public bool IsInjuncted { get; set; } = false;
        public Decimal? TheoreticalResult { get; set; }
        public Decimal? PracticalResult { get; set; }
        public Decimal? PaymentAmount { get; set; }
        public string? TrainingCenter { get; set; }
        public string? OldLicenseNumber { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? ThoreticalExamDate { get; set; }
        public DateTime? PracticalExamDate { get; set; }
        public int? PaymentDay { get; set; }
        public int? PaymentMonth { get; set; }
        public int? PaymentYear { get; set; }
        public int? ThoreticalExamDay { get; set; }
        public int? ThoreticalExamMonth { get; set; }
        public int? ThoreticalExamYear { get; set; }
        public int? PracticalExamDay { get; set; }
        public int? PracticalExamMonth { get; set; }
        public int? PracticalExamYear { get; set; }
        public DateTime? LastGivenDate { get; set; }
        public DateTime? LastRenewalDate { get; set; }
        public int? LastGivenDay { get; set; }
        public int? LastGivenMonth { get; set; }
        public int? LastGivenYear { get; set; }
        public int? LastRenewalYear { get; set; }
        public int? LastRenewalMonth { get; set; }
        public int? LastRenewalDay { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();
        public int? ApplicantId { get; set; }// Column name in the database
		public virtual Applicant? Applicant { get; set; } // Navigation property
		public int LicenseTypeId { get; set; }
        public int TrainingCenterId { get; set; }
        public int? LicenseLevelId { get; set; }

        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }

        //public string GetFullName()
        //{
        //    return $"{FirstName} {MiddleName} {LastName}".Trim();
        //}



    }

    public class LicenseSearchDto
    {
        public int LicenseId { get; set; }
        public int ApplicantId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? OldLicenseNumber { get; set; }
        public string? FullName { get; set; }

    }
    public enum RegistrationType
    {
        NewLicense,
        TransferLicense,
        DefanceForce
    }
}

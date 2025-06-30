using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using static DAV.Domain.Models.LMS.ApplicantRegistration.Applicant;

namespace DAV.Domain.Models.LMS.DrivingLicense
{
    public class License : Auditable
    {
        public int LicenseId { get; set; }
        public required string FirstName { get; set; }
        public required string FirstNameEnglish { get; set; }
        public required string MiddleName { get; set; }
        public required string MiddleNameEnglish { get; set; }
        public required string LastName { get; set; }
        public required string PhoneNumber { get; set; }
       public required string Email { get; set; }
		public required string LastNameEnglish { get; set; }
        public required DateTime BirthDate { get; set; }
        public int BirthDay { get; set; }
        public int BirthMonth { get; set; }
        public int  BirthYear { get; set; }
  
        public required string LicenseNumber { get; set; }
        public int? PaymentOrderId { get; set; }
        public  string? Photo { get; set; }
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
		public int IssueDay { get; set; }
		public int IssueMonth { get; set; }
		public int IssueYear { get; set; }
        public int ExpirationDay { get; set; }
        public int ExpirationMonth { get; set; }
        public int ExpirationYear { get; set; }

        public DateTime? ExpirationDate { get; set; }
       // public DateTime? PrintDate { get; set; }
        // use local language
        // about transfer License
        //public string? TransferFrom { get; set; }
        //public string? TransferTo { get; set; }
        public RegistrationType RegistrationType { get; set; }
        public BloodType Blood { get; set; }
       
        public DateTime? TransferedDate { get; set; }
        public int? TransferedsDay { get; set; }
        public int? TransferedsMonth { get; set; }
        public int? TransferedsYear { get; set; }
        //public DateTime? TransferedDay { get; set; }
        //public DateTime? TransferedMonth { get; set; }
        //public DateTime? TransferedYear { get; set; }
        public string? TransferedReason { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsTransfered { get; set; } = false;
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
        public int? LastRenewalDay { get; set; }
        public int? LastRenewalMonth { get; set; }
        public int? LastRenewalYear { get; set; }

        public int? ApplicantId { get; set; }// Column name in the database
        
        public int LicenseTypeId { get; set; }
        public int TrainingCenterId { get; set; }
        public int ? LicenseLevelId { get; set; }
        public virtual required LicenseType LicenseType { get; set; }
        public virtual  LicenseLevel? LicenseLevel { get; set; }
        public virtual  Applicant ? Applicant { get; set; }

      


    }

    public class AdditionalLicense : Auditable
    {
        public int AdditionalLicenseId { get; set; }
        public int LicenseTypeId { get; set; }
        public int LicenseId { get; set; }
        //public DateTime IssueDate { get; set; } = DateTime.Today;
        //public int IssueDay { get; set; }
        //public int IssueMonth { get; set; }
        //public int IssueYear { get; set; }
        //public int ExpirationDay { get; set; }
        //public int ExpirationMonth { get; set; }
        //public int ExpirationYear { get; set; }

        //public DateTime? ExpirationDate { get; set; }

    }
    public enum RegistrationType
    {
        NewLicense,
        TransferLicense,
        DefanceForce
    }

}

using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.LMS.ApplicantRegistration.Applicant;
using System.ComponentModel.DataAnnotations.Schema;


namespace DAV.Application.Dtos.LMS.ApplicantRegistrationDtos
{
    public class ApplicantDto :AuditableDto
    {
        //public object LicenseLevel;


        public int ApplicantId { get; set; }

        public required string FirstName { get; set; }
        public required string FirstNameEnglish { get; set; }
        public required string MiddleName { get; set; }
        public required string MiddleNameEnglish { get; set; }
        public required string LastName { get; set; }
        public required string LastNameEnglish { get; set; }
        public Gender Gender { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Date { get; set; }
      
        public required DateTime BirthDate { get; set; }
        public required string BirthPlace { get; set; }
        public required DateTime RegistrationDate { get; set; }
        public required string PhoneNumber { get; set; }
        // public required Nationality Nationalty { get; set; }
        public required string Email { get; set; }
        public string ? ApplicantPhoto { get; set; }
        public string? OldApplicantId { get; set; }
        public string? HouseNumber { get; set; }
        public string? HealthCheckUp { get; set; }
        public DateTime? TriningTimeFrom { get; set; }
        public int? TriningTimefromDay { get; set; }
        public int? TriningTimefromMonth { get; set; }
        public int? TriningTimefromYear { get; set; }
        public DateTime? TriningTimeUpTo { get; set; }
        public int? TriningTimeUpToDay { get; set; }
        public int? TriningTimeUpToMonth { get; set; }
        public int? TriningTimeUpToYear { get; set; }
        public int? RegistrationDay { get; set; }
        public int? RegistrationMonth { get; set; }
        public int? RegistrationYear { get; set; }
        public string? KebeleName { get; set; }
        public string? VerifiedByFullName { get; set; }
        public string? RegistredFullName { get; set; }
        public ApprovalStatus Approval { get; set; }
        public Language Language { get; set; }
        public BloodType Blood { get; set; }

        public ExamStatus TheoreticalExam { get; set; }//enum  appprvefor trainning, pass, 3 status
        public ExamStatus PracticalExam { get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }

        public int? KebeleId { get; set; }
        public int TrainingCenterId { get; set; }
        public int EducationLevelId { get; set; }
        public int LicenseLevelId { get; set; }
        public required int LicenseTypeId { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [NotMapped]
        public string? FullName { get; private set; }

    }
	public enum ApprovalStatus
	{
		Pending,
		Approved,
		Rejected
	}


}

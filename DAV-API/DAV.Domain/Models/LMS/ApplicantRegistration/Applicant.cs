using DAV.Domain.Common;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.LMS.Examination;
using System.ComponentModel.DataAnnotations.Schema;


namespace DAV.Domain.Models.LMS.ApplicantRegistration
{
	public class Applicant : Auditable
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
		public required DateTime BirthDate { get; set; }
		  public required string BirthPlace { get; set; }
		  public required DateTime RegistrationDate { get; set; }
		  public required string PhoneNumber { get; set; }
		// public required Nationality Nationalty { get; set; }
		  public required string Email { get; set; }
		 public  string ? ApplicantPhoto { get; set; }
		 public  string ? OldApplicantId { get; set; }
		  public string? HouseNumber { get; set; }
		  public string? HealthCheckUp { get; set; }
		  public DateTime? TriningTimeFrom{ get; set; }
		  public int? TriningTimefromDay{ get; set; }
		  public int? TriningTimefromMonth { get; set; }
		  public int? TriningTimefromYear { get; set; }
        public DateTime? TriningTimeUpTo { get; set; }
        public int? TriningTimeUpToDay { get; set; }
        public int? TriningTimeUpToMonth { get; set; }
        public int? TriningTimeUpToYear { get; set; }
        public int? RegistrationDay { get; set; }
        public int? RegistrationMonth { get; set; }
        public int? RegistrationYear { get; set; }

        public int Year { get; set; }
		  public int Month { get; set; }
		  public int Date { get; set; }


		public ApprovalStatus Approval { get; set; }
		public Language Language { get; set; }
		public BloodType Blood { get; set; }
		
		public ExamStatus TheoreticalExam { get; set; }//enum  appprvefor trainning, pass, 3 status
		public ExamStatus PracticalExam { get; set; }
		public int CountryId { get; set; }
		public int RegionId { get; set; }
		public int ZoneId { get; set; }
		public int WeredaId { get; set; }
		public string? KebeleName { get; set; }

		public int? KebeleId { get; set; }
		public int EducationLevelId { get; set; }
		public int LicenseLevelId { get; set; }
        
    
        public required int LicenseTypeId { get; set; }
        public virtual required LicenseType LicenseType { get; set; }
		public virtual required LicenseLevel LicenseLevel { get; set; }
		public int TrainingCenterId { get; set; }
		public   virtual required  TrainingCenter TrainingCenter { get; set; }   
		public virtual ICollection<ApplicantDocument> ApplicantDocuments { get; set; }
		public virtual ICollection<Notification> Notifications { get; set; }
		public virtual ICollection<License> Licenses { get; set; }
		//public virtual ICollection<Exam> Exams  { get; set; }

		// Navigation property

		// trainnin center foriegn key

		public enum ApprovalStatus
		{
			Pending,
			Approved,
			Rejected
		}
	  

		public enum EducationLevel
		{
		 HighSchoole,
		 Preparatory,
		 Diploma,
		 Degree,
		 Masters,
		 PHD

		 
		}
		public enum BloodType
		{
			Other =0,
			A_Positive =1,
			A_Negative=2,
			B_Positive=3,
			B_Negative=4,
			AB_Positive=5,
			AB_Negative=6,
			O_Positive=7,
			O_Negative=8
		   
				


		}

	}
	public class ApplicantAdditionalLicense : Auditable 
	{
		public int ApplicantAdditionalLicenseId { get; set; }
		public int LicenseTypeId { get; set; }
		public int ApplicantId { get; set; }

	}
	public class ApplicantDocument : Auditable // file attachment 
	{
		public int ApplicantDocumentId { get; set; }
		public ApplicantDocumentType ApplicantDocumentTypes { get; set; }
		public required string FilePath { get; set; } = string.Empty;
		public required string FileName { get; set; } = string.Empty;
		public long FileSize { get; set; } = 0;
		public string? ContentType { get; set; } = string.Empty;
		public int ApplicantId { get; set; }
		
	}
	public enum ApplicantDocumentType
	{
		Id,
		EducationalDocuments,
		OtherDocuments,
	}
}

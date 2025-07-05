using DAV.Client.Models.Common;
using DAV.Client.Models.Settings;
using DAV.Client.Models.SIMS.StudentBio;
using DAV.Domain.Models.LMS.DrivingLicense;
using static DAV.Domain.Models.LMS.ApplicantRegistration.Applicant;

namespace DAV.Client.Models.SIMS.StudentRegistration
{
    public class StudentRegistration
    {
        public int StudentRegistrationId { get; set; }
        public int StudentBioId { get; set; }
        public required string FirstName { get; set; }
        public required string MiddleName { get; set; }
        public required string LastName { get; set; }
        public required DateTime BirthDate { get; set; }
        public required string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ResidenceAddress { get; set; }
        public string? ElementarySchool { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianContact { get; set; }
        public string? GuardianAdress { get; set; }
        public EconomicStatus EconomicStatuses { get; set; }
        public ApprovalStatus Approval { get; set; }
        public Gender Gender { get; set; }
        public GradeLevel GradeLevel { get; set; }

        // public StudentBio StudentBioID { get; set; } = null!;

        public required string AcadamicYear { get; set; }
        public DateTime RegistrationDate { get; set; }
        public RegistrationStatus RegistrationStatus { get; set; }
        public StuRegistrationType RegistrationType { get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public string? KebeleName { get; set; }
    }
    public enum RegistrationStatus
    {
        Pending,
        Approved,
        Rejected,
        Withdrawn,
        ReAdmitted
    }
    public enum StuRegistrationType
    {
        NewStudent,
        NextGradLevel
    }
}

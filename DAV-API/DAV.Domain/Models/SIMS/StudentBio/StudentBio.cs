using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.SIMS.StudentRegistration;
using System;
using System.Collections.Generic;
using GradeLevel = DAV.Domain.Models.Settings.GradeLevel;

namespace DAV.Domain.Models.SIMS.StudentBioInfo
{
    public class StudentBio : Auditable
    {
        public int StudentBioId { get; set; }
        public required string FirstName { get; set; }
        public required string MiddleName { get; set; }
        public required string LastName { get; set; }
        public required DateTime BirthDate { get; set; }
        public required string PhoneNumber { get; set; }
        public  string ?AlternativePhoneNumber { get; set; }

        public  string? City { get; set; }
        public string? HouseNumber { get; set; }
        public string? Email { get; set; }
        public string? ResidenceAddress { get; set; }
        public string? ElementarySchool { get; set; }
        public string? AcadamicYearCompleted { get; set; }
        public string? TransferCertificateNumber { get; set; }
        public string? PostalCode { get; set; }
        public string? StreetName { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianContact { get; set; }
        public string? GuardianAdress { get; set; }
        public int StudentRegistrationId { get; set; }
        public Gender Gender { get; set; }
        public EconomicStatus EconomicStatuses { get; set; }
        public StudentStatus StudentStatus { get; set; }
        public ApprovalStatus Approval { get; set; }
        public string? Photo { get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public string? KebeleName { get; set; }
        public string? FahersName { get; set; }
        public string? FathersContact { get; set; }
        public string? MothersName { get; set; }
        public string? MothersContact { get; set; }
        public GradeLevel GradeLevel { get; set; }

        public virtual ICollection<StudentCourseRegistration> Registrations { get; set; }
      = new List<StudentCourseRegistration>();
        // public ICollection<StudentRegistration> Registrations { get; set; } = new List<StudentRegistration>();
    }

    public enum EconomicStatus
    {
        Low,
        Medium,
        High,
        Unknown
    }

    public enum StudentStatus
    {
        Active,
        InActive,
        Withdrawn,
        ReAdmitted
    }
    public enum ApprovalStatus
    {
        Pending,
        Approved,
        Rejected
    }
}

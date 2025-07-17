using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.StudentRegistration
{
    public class StudentRegistrationDto: AuditableDto
    {
        public int StudentRegistrationId { get; set; }

        //public int StudentBioId { get; set; }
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
        public StudentStatus StudentStatus { get; set; }
        public ApprovalStatus Approval { get; set; }
        public Gender Gender { get; set; }
        public Domain.Models.Settings.GradeLevel GradeLevel { get; set; }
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
}


using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.KSHSMSCourseRelated
{
    public class StudentSectionDto : AuditableDto
    {
        public int Id { get; set; }
        public int StudentBioId { get; set; }
        //public StudentBioDto Student { get; set; } = new();
        public int SectionId { get; set; }
        //public SectionDto Section { get; set; } = new();
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExitDate { get; set; }
        public string Status { get; set; } = "Active";
    }
    public class StudentSectionListDto 
    {  
        public int Id { get; set; }
        public int StudentBioId { get; set; }
        public StudentBioDto Student { get; set; }
        public int SectionId { get; set; }
        public SectionGetDto Section { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExitDate { get; set; }
        public string Status { get; set; } = "Active";
    }
    public class StudentBioDto
    {
        public int StudentBioId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public Gender Gender { get; set; }
        public int? CurrentSectionId { get; set; }
    }

    //public class SectionDto
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; } = string.Empty;
    //    public int ClassId { get; set; }
    //    public string ClassName { get; set; } = "N/A";
    //    public int Capacity { get; set; }
    //    public int CurrentStudents { get; set; }
    //}
    public class StudentSectionExportDto
    {
        public int StudentBioId { get; set; }
        public string StudentName { get; set; }
        public Gender Gender { get; set; }
        public string SectionName { get; set; }
        public int GradeLevel { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; }
    }
    public class AssignmentDataDto
    {
        public List<StudentBioDto> UnassignedStudents { get; set; }
        public List<SectionGetDto> AvailableSections { get; set; }
    }
    public class AssignmentListDataDto
    {
            public int Id { get; set; }
            public int StudentBioId { get; set; }
            public StudentBioDto Student { get; set; }
            public int SectionId { get; set; }
            public SectionDto Section { get; set; }
            public DateTime EnrollmentDate { get; set; }
            public DateTime? ExitDate { get; set; }
            public string Status { get; set; }
        public List<StudentBioDto> UnassignedStudents { get; set; }
        public List<SectionGetDto> AvailableSections { get; set; }
    }
}
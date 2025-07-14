
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.KSHSMSCourseRelated

{
    // StudentRegistrationRequestDto.cs
    // Remove the unused property
    public class StudentRegistrationRequestDto : AuditableDto
    {
        [Required(ErrorMessage = "Student ID is required")]
        public int StudentBioId { get; set; }

        [Required(ErrorMessage = "Grade level is required")]
        [Range(1, 13, ErrorMessage = "Grade level must be between 1 and 13")]
        public int GradeLevel { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int SemesterId { get; set; }
        public int? SectionId { get; set; }

        //public int StudentSectionId { get; set; }
        // KEEP ONLY THE PROPERTY YOU ACTUALLY USE
        [Required(ErrorMessage = "At least one course must be selected")]
        [MinLength(1, ErrorMessage = "At least one course must be selected")]
        public List<int> SelectedCourseIds { get; set; } = new();
        public int StudentSectionId { get; internal set; }
    }
    // In your ASP.NET Core controller
    public class RegistrationRequest
    {
        [Required(ErrorMessage = "Student ID is required")]
        public int StudentBioId { get; set; }

        [Required(ErrorMessage = "Grade level is required")]
        [Range(1, 12, ErrorMessage = "Invalid grade level")]
        public int GradeLevel { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int SemesterId { get; set; }
        public int? SectionId { get; set; }

        public int StudentSectionId { get; set; }
        [Required(ErrorMessage = "At least one course must be selected")]
        [MinLength(1, ErrorMessage = "At least one course must be selected")]
        public List<int> SelectedCourseIds { get; set; } = new List<int>();
    }
    public class RegistrationSummaryDto
    {
        public int StudentRegistrationId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int GradeLevel { get; set; }
        public int SemesterId { get; set; }
        public int CourseCount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    }
    public class RegistrationResult
    {
        public bool Success { get; }
        public string Message { get; }
        public int RegisteredCount { get; }

        public RegistrationResult(bool success, string message, int count = 0)
        {
            Success = success;
            Message = message;
            RegisteredCount = count;
        }
    }
    public class StudentSearchResultDto
    {
        public int StudentRegistrationId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int GradeLevel { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
    public class RegistrationStatusDto
    {
        public string Status { get; set; }
        public DateTime RegistrationDate { get; set; }
        public List<CurriculumCourse> Courses { get; set; } = new();
    }
    // RegistrationListItemDto.cs
    namespace DAV.Application.Dtos.KSHSMSCourseRelated
    {
        public class RegistrationListItemDto
        {
            public int Id { get; set; }
            public int StudentSectionId { get; set; }
            public int StudentRegistrationId { get; set; }
            public string StudentFullName { get; set; }
            public GradeLevel GradeLevel { get; set; }
            public int SemesterId { get; set; }
            public string SemesterName { get; set; }
            public int CourseCount { get; set; }
            public DateTime CreatedDate { get; set; } 
            public List<int> CourseIds { get; set; } = new List<int>();
        }
    }
    
    // RegistrationDetailsDto.cs
    namespace DAV.Application.Dtos.KSHSMSCourseRelated
    {
        public class RegistrationDetailsDto
        {
            public int Id { get; set; }
            public int StudentRegistrationId { get; set; }
            public string StudentFullName { get; set; }
            public GradeLevel GradeLevel { get; set; }
            public int SemesterId { get; set; }
            public string SemesterName { get; set; }
            public DateTime SemesterStartDate { get; set; }
            public DateTime RegistrationDate { get; set; }
            public DateTime SemesterEndDate { get; set; }
            public List<CurriculumCourseDto> Courses { get; set; } = new List<CurriculumCourseDto>();
            public int StudentSectionId { get; set; }
        }
    }
}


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
    public class StudentSectionDto : AuditableDto
    {
        public int Id { get; set; }

        [Required]
        public int StudentBioId { get; set; }

        [Required]
        public int SectionId { get; set; }
        public Section Section { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExitDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active, Transferred, Graduated

        // Links to course registrations
        public List<StudentCourseRegistration> CourseRegistrations { get; set; } = new();
    }
}
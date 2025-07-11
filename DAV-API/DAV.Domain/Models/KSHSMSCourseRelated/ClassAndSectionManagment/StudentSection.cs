
using DAV.Domain.Common;
using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Models
{
    public class StudentSection : Auditable
    {
        public int Id { get; set; }

        [Required]
        public int StudentBioId { get; set; }
        public StudentBio StudentBio { get; set; }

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
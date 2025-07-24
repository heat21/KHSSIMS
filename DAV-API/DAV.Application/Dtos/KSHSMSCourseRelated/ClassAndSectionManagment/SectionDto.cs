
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
    public class SectionDto : AuditableDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } // e.g., "A", "B", "C"
        public string? ClassName { get; set; } // e.g., "A", "B", "C"
        public int? CurrentStudents { get; set; } // e.g., "A", "B", "C"

        [Required]
        public int ClassId { get; set; }
        //public ClassDto Class { get; set; }

        [Required]
        public int SemesterId { get; set; }
      // public SemesterDto Semester { get; set; }

        public int Capacity { get; set; } = 30;
        public int CurrentEnrollment { get; set; }
        // Navigation properties
        //public List<StudentSection> StudentSections { get; set; } = new();
        // public List<ClassSchedule> Schedules { get; set; } = new();
    } 
    public class SectionGetDto 
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } // e.g., "A", "B", "C"
        public string? ClassName { get; set; } // e.g., "A", "B", "C"
        public int? CurrentStudents { get; set; } // e.g., "A", "B", "C"

        [Required]
        public int ClassId { get; set; }
        public ClassDto Class { get; set; }

        [Required]
        public int SemesterId { get; set; }
       public SemesterDto Semester { get; set; }

        public int Capacity { get; set; } = 30;
        public int CurrentEnrollment { get; set; }
        // Navigation properties
        //public List<StudentSection> StudentSections { get; set; } = new();
        // public List<ClassSchedule> Schedules { get; set; } = new();
    }
    public class CreateSectionDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } // e.g., "A", "B", "C"

        [Required]
        public int ClassId { get; set; }
        //public Class Class { get; set; }

        [Required]
        public int SemesterId { get; set; }
        //public Semester Semester { get; set; }

        public int Capacity { get; set; } = 30;
    }
    // Use either SectionDto or SectionGetDto consistently throughout your application
    // Here's a unified version:

    public class SectionlistDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;
        public int? CurrentStudents { get; set; }

        [Required]
        public int ClassId { get; set; }
        public ClassDto Class { get; set; } = new();

        [Required]
        public int SemesterId { get; set; }
        public SemesterDto Semester { get; set; } = new();

        public int Capacity { get; set; } = 30;
        public int CurrentEnrollment { get; set; }
    }
    public class SectionReadDto : AuditableDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } // e.g., "A", "B", "C"

        [Required]
        public int ClassId { get; set; }
        public ClassDto Class { get; set; }

        [Required]
        public int SemesterId { get; set; }
        public SemesterDto Semester { get; set; }

        public int Capacity { get; set; } = 30;
        public int CurrentEnrollment { get; set; }
        // Navigation properties
        //public List<StudentSection> StudentSections { get; set; } = new();
        // public List<ClassSchedule> Schedules { get; set; } = new();
    }

    public class SectionMinimalDto
        {
            public int Id { get; set; }

            [Required]
            [StringLength(10)]
            public string Name { get; set; } = string.Empty;

            public string Code { get; set; } = string.Empty;

            [Required]
            public int ClassId { get; set; }

            [Required]
            public int SemesterId { get; set; }

            public int Capacity { get; set; } = 30;

            // Optional: Add basic class/semester names if needed
            public string ClassName { get; set; } = string.Empty;
            public string SemesterName { get; set; } = string.Empty;
        }
    
}

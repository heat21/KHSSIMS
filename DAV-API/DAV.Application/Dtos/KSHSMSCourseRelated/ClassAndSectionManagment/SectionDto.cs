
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

        [Required]
        public int ClassId { get; set; }
        public Class Class { get; set; }

        [Required]
        public int SemesterId { get; set; }
        public Semester Semester { get; set; }

        public int Capacity { get; set; } = 30;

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

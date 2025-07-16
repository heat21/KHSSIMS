
using DAV.Domain.Common;
using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Models
{
    public class Section : Auditable
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; } // e.g., "A", "B", "C"
        public string Code { get; set; } // e.g., "A", "B", "C"

        [Required]
        public int ClassId { get; set; }
        public Class Class { get; set; }

        [Required]
        public int SemesterId { get; set; }
        public Semester Semester { get; set; }

        public int Capacity { get; set; } = 30;

        // Navigation properties
        public List<StudentSection> StudentSections { get; set; } = new();
       // public List<ClassSchedule> Schedules { get; set; } = new();
    }
}

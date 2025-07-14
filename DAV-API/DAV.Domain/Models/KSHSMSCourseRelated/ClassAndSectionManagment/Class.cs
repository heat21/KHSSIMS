
using DAV.Domain.Common;
using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;
using static System.Collections.Specialized.BitVector32;
using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Models
{
    public class Class : Auditable
    {
        public int Id { get; set; }

        [Required]
        public GradeLevel GradeLevel { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } // e.g., "Science", "Commerce", "Regular"

        [StringLength(10)]
        public string Code { get; set; } // e.g., "SCI-9", "COM-11"

        // Navigation properties
        public List<Section> Sections { get; set; } = new();
       // public List<CurriculumCourse> CurriculumCourses { get; set; } = new();
    }
}

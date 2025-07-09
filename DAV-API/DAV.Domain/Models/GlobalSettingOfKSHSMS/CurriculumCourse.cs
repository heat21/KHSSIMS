
using DAV.Domain.Common;
using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAV.Domain.Models
{
    public class CurriculumCourse :Auditable
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; }

        [Required]
        [Range(1, 13)]
        public int GradeLevel { get; set; }
        public string? Status { get; set; }
        public int PeriodAllotmentPerWeek { get; set; }

        // Navigation property to SubjectPassMarks
        public List<SubjectPassMark> SubjectPassMarks { get; set; } = new();
    }
}

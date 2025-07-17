using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.SIMS.Assessment
{
    public class TeacherCourseAssign:Auditable
    {
        public int TeacherCourseAssignId { get; set; }
        public int TeacherId { get; set; }
        public int SectionId { get; set; }
        public int SemesterId { get; set; }
        public Semester Semester { get; set; }

        public int CurriculumCourseId { get; set; }
        public CurriculumCourse Course { get; set; }
        public Teacher Teacher { get; set; }
        public Section Section { get; set; }
        Common.GradeLevel GradeLevel { get; set; }
        public string? TeacherName { get; set; } = string.Empty;
        public string ?CourseName { get; set; } = string.Empty;
        public string ?GradeLevelName { get; set; } = string.Empty;
        public string ?SectionName { get; set; } = string.Empty;
        public string ?SemesterName { get; set; } = string.Empty;
    }
}
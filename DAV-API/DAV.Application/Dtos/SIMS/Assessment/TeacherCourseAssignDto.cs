using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.Assessment
{
    public class TeacherCourseAssignDto
    {
        public int TeacherCourseAssignId { get; set; }
        public int TeacherId { get; set; }

        public int CurriculumCourseId { get; set; }
        // public CurriculumCourse Course { get; set; }
        //public  Teacher teacher { get; set; }
        public int SemesterId { get; set; }
        public int SectionId { get; set; }

        public Domain.Models.Settings.GradeLevel GradeLevel { get; set; }
        public string? TeacherName { get; set; }
        public string? CourseName { get; set; }
        public string? GradeLevelName { get; set; }
        public string? SectionName { get; set; }
        public string? SemesterName { get; set; }
    }

}

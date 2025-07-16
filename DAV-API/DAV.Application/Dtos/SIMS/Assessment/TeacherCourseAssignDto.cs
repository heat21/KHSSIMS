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
        public int TeacherId { get; set; }

        public int CurriculumCourseId { get; set; }
        public CurriculumCourse Course { get; set; }
        public  Teacher teacher { get; set; }
        GradeLevel GradeLevel { get; set; }
    }

}

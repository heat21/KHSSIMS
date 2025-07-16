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
         
        public int CurriculumCourseId { get; set; }
        public CurriculumCourse Course { get; set; }
        public Teacher teacher { get; set; }
        GradeLevel GradeLevel { get; set; }
    }
}
using DAV.Client.Models.Common;

namespace DAV.Client.Models.SIMS.Assessment
{
    public class TeacherCourseAssign
    {
        public int TeacherCourseAssignId { get; set; }
        public int TeacherId { get; set; }
        public int SemesterId { get; set; }
        public int SectionId { get; set; }
        public int CurriculumCourseId { get; set; }
       // public CurriculumCourse Course { get; set; }
       // public Teacher teacher { get; set; }
        //GradeLevel GradeLevel { get; set; }
        public int GradeLevel { get; set; }
        public string? TeacherName { get; set; } = string.Empty;
        public string? CourseName { get; set; } = string.Empty;
        public string? GradeLevelName { get; set; } = string.Empty;
        public string? SectionName { get; set; } = string.Empty;
        public string? SemesterName { get; set; } = string.Empty;
    }
}

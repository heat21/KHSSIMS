using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models;

public class TeacherCourseAssign : Auditable
{
    public int TeacherCourseAssignId { get; set; }

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }

    public int SectionId { get; set; }
    public Section Section { get; set; }

    public int SemesterId { get; set; }
    public Semester Semester { get; set; }

    public int CurriculumCourseId { get; set; }
    public CurriculumCourse Course { get; set; }

    public DAV.Domain.Common.GradeLevel GradeLevel { get; set; } // <- Enum, not a navigation property

    // Optional display strings
    public string? TeacherName { get; set; }
    public string? CourseName { get; set; }
    public string? GradeLevelName { get; set; }
    public string? SectionName { get; set; }
    public string? SemesterName { get; set; }
}

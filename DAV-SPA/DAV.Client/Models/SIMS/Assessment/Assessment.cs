using DAV.Client.Models.Common;
using DAV.Client.Models.Settings;
using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.SIMS.Assessment
{
	public class Assessment
	{
        public int AssessmentId { get; set; }

        public int CurriculumCourseId { get; set; }


        public int AssessmentTypeId { get; set; }


        public DateTime DateGiven { get; set; }


        // Course information
        public int TeacherCourseAssignId { get; set; }

        public AssessmentStatus Status { get; set; }

        // For inactive assessments managed by registrar
        public int? StudentBioId { get; set; } // Optional, only for inactive assessments

        // For active assessments managed by teachers


        // Assessment details
        public GradeLevel GradeLevel { get; set; }
        [Range(1, 100, ErrorMessage = "Total marks must be between 1 and 100.")]
        public decimal TotalMarks { get; set; } = 100;


        // Fields specific to inactive assessments
        public AssessmentType? AssessmentType { get; set; }
        public bool IsFixedAssessment { get; set; } // Flag for fixed assessments
        public string? FixedAssessmentDescription { get; set; } // Description for fixed assessments

        // Scores collection
    }

    public enum AssessmentStatus
    {
        Active,     // Managed by teacher, with assessment type
        Inactive    // Managed by registrar, fixed assessment
    }
}


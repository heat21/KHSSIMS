using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GradeLevel = DAV.Domain.Models.Settings.GradeLevel;

namespace DAV.Domain.Models.SIMS.Assessment
{
    public class Assessment : Auditable
    {
        public int AssessmentId { get; set; }

        // Course information
       public int TeacherCourseAssignId { get; set; }
        //public CurriculumCourse Course { get; set; }
        public TeacherCourseAssign TeacherCourse { get; set; }

        // Grade level information
        public GradeLevel GradeLevel { get; set; }

        // Assessment status (Active/Inactive)
        public AssessmentStatus Status { get; set; }

        // For inactive assessments managed by registrar
        public int? StudentBioId { get; set; } // Optional, only for inactive assessments

        // For active assessments managed by teachers
        public int? AssessmentTypeId { get; set; } // Nullable for inactive assessments
        public AssessmentType? AssessmentType { get; set; }

        // Assessment details
        public DateTime DateGiven { get; set; }
        public decimal TotalMarks { get; set; } = 100; // Default to 100 marks

        // Fields specific to inactive assessments
        public bool IsFixedAssessment { get; set; } // Flag for fixed assessments
        public string ?FixedAssessmentDescription { get; set; } // Description for fixed assessments

        // Scores collection
        public ICollection<StudentAssessmentScore> Scores { get; set; } = new List<StudentAssessmentScore>();

        // Validation method to ensure proper state
        public bool IsValid()
        {
            // Active assessments must have an assessment type and no StudentBioId
            if (Status == AssessmentStatus.Active)
            {
                return AssessmentTypeId.HasValue && StudentBioId == null;
            }

            // Inactive assessments can have either StudentBioId (for specific student) or be general
            return true;
        }
    }

    public enum AssessmentStatus
    {
        Active,     // Managed by teacher, with assessment type
        Inactive    // Managed by registrar, fixed assessment
    }
}
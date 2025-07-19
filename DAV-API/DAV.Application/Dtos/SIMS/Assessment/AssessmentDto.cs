using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Application.Dtos.SIMS.Assessment
{
	public class AssessmentDto
	{
		public int AssessmentId { get; set; }

        public int CurriculumCourseId { get; set; }


        public int AssessmentTypeId { get; set; }
		

		public DateTime DateGiven { get; set; }

        public GradeLevel GradeLevel { get; set; }
        // Course information
        public int TeacherCourseAssignId { get; set; }
     
        public AssessmentStatus Status { get; set; }

        // For inactive assessments managed by registrar
        public int? StudentBioId { get; set; } // Optional, only for inactive assessments

        // For active assessments managed by teachers
       

        // Assessment details
       
        public decimal TotalMarks { get; set; } = 100; // Default to 100 marks

        // Fields specific to inactive assessments
        public bool IsFixedAssessment { get; set; } // Flag for fixed assessments
        public string? FixedAssessmentDescription { get; set; } // Description for fixed assessments

        // Scores collection
    }
}

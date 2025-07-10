using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.SIMS.Assessment
{
	public class Assessment:Auditable
	{
		public int AssessmentId { get; set; }

		public int CurriculumCourseId { get; set; }
		public CurriculumCourse Course { get; set; }

		public int AssessmentTypeId { get; set; }
		public AssessmentType? AssessmentType { get; set; }

		public DateTime DateGiven { get; set; }

		public ICollection<StudentAssessmentScore> Scores { get; set; } = new List<StudentAssessmentScore>();
	}

}

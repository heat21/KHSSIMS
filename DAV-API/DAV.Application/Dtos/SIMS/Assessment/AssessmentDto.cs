using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.Assessment
{
	public class AssessmentDto
	{
		public int AssessmentId { get; set; }

		public int CourseId { get; set; }
		//public Course? Course { get; set; }

		public int AssessmentTypeId { get; set; }
		//public AssessmentType? AssessmentType { get; set; }

		public DateTime DateGiven { get; set; }

		//public ICollection<StudentAssessmentScore> Scores { get; set; } = new List<StudentAssessmentScore>();
	}
}

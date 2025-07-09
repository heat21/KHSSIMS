using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.Assessment
{
	public class StudentAssessmentScoreDto
	{
		public int StudentRegistrationId { get; set; }
		public string FullName { get; set; } = string.Empty;
		public double Score { get; set; }
		public int AssessmentId { get; set; }
	}
}

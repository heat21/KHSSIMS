using DAV.Domain.Common;
using DAV.Domain.Models.SIMS.StudentRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimsStudentRegistration = DAV.Domain.Models.SIMS.StudentRegistration.StudentRegistration;


namespace DAV.Domain.Models.SIMS.Assessment
{
	public class StudentAssessmentScore:Auditable
	{

		public int StudentRegistrationId { get; set; }  // FK — required
		public int AssessmentId { get; set; }  // FK — required

		public SimsStudentRegistration ? Student { get; set; } // navigation — optional

		public Assessment? Assessment { get; set; }  // optional
		public double Score { get; set; }
	}

	}


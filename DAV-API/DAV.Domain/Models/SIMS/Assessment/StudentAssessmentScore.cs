using DAV.Domain.Common;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimsStudentBio = DAV.Domain.Models.SIMS.StudentBioInfo.StudentBio;


namespace DAV.Domain.Models.SIMS.Assessment
{
	public class StudentAssessmentScore:Auditable
	{

        public int StudentBioId { get; set; }
        public int AssessmentId { get; set; }  // FK — required

		public SimsStudentBio Student { get; set; } // navigation — optional

		public Assessment Assessment { get; set; }  // optional
		public double Score { get; set; }
	}

	}


using DAV.Client.Models.Settings;

namespace DAV.Client.Models.SIMS.Assessment
{
	public class Assessment
	{

        public int AssessmentId { get; set; }
        public int AssessmentTypeId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string AssessmentTypeName { get; set; } = string.Empty;
        public DateTime DateGiven { get; set; }
        public AssessmentType? AssessmentType { get; set; }
    }
	}


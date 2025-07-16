using DAV.Client.Models.Common;
using DAV.Client.Models.Settings;

namespace DAV.Client.Models.SIMS.Assessment
{
	public class Assessment
	{

        public int AssessmentId { get; set; }
        public int GradeLevel { get; set; }
        public int AssessmentTypeId { get; set; }
        public int CurriculumCourseId { get; set; }
        public string AssessmentTypeName { get; set; } = string.Empty;
        public DateTime DateGiven { get; set; }
        public AssessmentType? AssessmentType { get; set; }
    }
	}


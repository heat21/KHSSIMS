namespace DAV.Client.Models.Settings
{
	public class AssessmentType
	{
		public int AssessmentTypeId { get; set; }

		public required string Name { get; set; }

		public double MaxScore { get; set; }

		public double Weight { get; set; }
		// e.g., 10%, 30%, 60% of final grade

		// public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
	}
}

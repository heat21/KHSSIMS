namespace DAV.Client.Models.SIMS.Assessment
{
	public class StudentAssessmentScore
	{
		public int StudentRegistrationId { get; set; }
		public string FullName { get; set; } = string.Empty;
		public double Score { get; set; }
		public int AssessmentId { get; set; }
	}
}

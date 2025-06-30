namespace DAV.Client.Models.Common
{
	public class Auditable
	{
		public string? CreatedBy { get; set; } = string.Empty;
		public string? ModifiedBy { get; set; }
		public DateTime CreatedDate { get; set; } = DateTime.Now;
		public DateTime? ModifiedDate { get; set; }
	}
}

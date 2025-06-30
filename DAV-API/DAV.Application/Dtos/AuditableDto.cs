namespace DAV.Application.Dtos
{
	public abstract class AuditableDto
	{
		public  string? CreatedBy { get; set; } = string.Empty;
		public string? ModifiedBy { get; set; }
		public DateTime CreatedDate { get; set; } = DateTime.Now;
		public DateTime? ModifiedDate { get; set; }
	}
}

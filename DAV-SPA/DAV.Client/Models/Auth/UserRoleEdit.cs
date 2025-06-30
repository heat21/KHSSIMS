namespace DAV.Client.Models.Auth
{
	public class UserRoleEdit
	{
		public string? RoleId { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
		public string Category { get; set; } = null!;
		public bool IsAssigned { get; set; } = false;
	}
}

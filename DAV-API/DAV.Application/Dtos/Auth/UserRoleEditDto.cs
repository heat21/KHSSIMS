namespace DAV.Application.Dtos.Auth
{
	public class UserRoleEditDto
	{
		public string? RoleId { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
		public string Category { get; set; } = null!;
		public bool IsAssigned { get; set; } = false;
	}
}


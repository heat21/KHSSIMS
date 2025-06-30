namespace DAV.Application.Dtos.Auth
{
	public class UserEditDto
	{
		//public string? UserId { get; set; } = string.Empty;
		public string UserName { get; set; } = string.Empty;
		public string FirstName { get; set; } = null!;
		public string MiddleName { get; set; } = null!;
		public string LastName { get; set; } = null!;
		public string? Email { get; set; }
		public string? PhoneNumber { get; set; } = null!;

		public List<UserRoleEditDto>? RoleAssignments { get; set; } = null!;
	}
}


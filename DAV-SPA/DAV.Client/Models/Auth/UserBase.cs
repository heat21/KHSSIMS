using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.Auth
{
	public class UserBase
	{
		[Required]
		[Display(Name = "User Name")]
		public string UserName { get; set; } = string.Empty;

		[Required]
		[Display(Name = "First Name")]
		public string FirstName { get; set; } = null!;
		
		[Required]
		[Display(Name = "Middle Name")]
		public string MiddleName { get; set; } = null!;

		[Required]
		[Display(Name = "Last Name")]
		public string LastName { get; set; } = null!;

		[RegularExpression(pattern: "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "Please provide valid email")]
		[DataType(DataType.EmailAddress)]
		public string? Email { get; set; }

		[RegularExpression(pattern: "^(?:\\+251|0)\\d{9}$", ErrorMessage = "Please provide valid phone number")]
		//[DataType(DataType.PhoneNumber)]
		public string? PhoneNumber { get; set; } = null!;
		public List<string>? Permissions { get; set; } = new();

		public List<UserRoleEdit>? RoleAssignments { get; set; } = new List<UserRoleEdit>();
	}
}

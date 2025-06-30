using System.ComponentModel.DataAnnotations;

namespace DAV.Application.Dtos.Auth
{
	public class PasswordResetDto
	{
		[Display(Name = "New Password")]
		[Required]
		[MinLength(6, ErrorMessage = "Password should be at least 6 characters long.")]
		public string NewPassword { get; set; } = null!;

		[Required]
		public string UserName { get; set; } = null!;
	}
}


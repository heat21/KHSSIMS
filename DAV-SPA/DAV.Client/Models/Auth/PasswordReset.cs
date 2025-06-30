using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.Auth
{
	public class PasswordReset
	{
		[Display(Name ="New Password")]
		[Required]
		[MinLength(6, ErrorMessage ="Password should be at least 6 characters long.")]
		public string NewPassword { get; set; } = null!;

		[Display(Name ="Confirm Password")]
		[Required]
		[Compare(nameof(NewPassword), ErrorMessage = "Passwords don't match.")]
		public string ConfirmPassword { get; set; } = null!;
	}
	public class PasswordResetSubmit
	{
		[Display(Name ="New Password")]
		[Required]
		[MinLength(6, ErrorMessage ="Password should be at least 6 characters long.")]
		public string NewPassword { get; set; } = null!;

		[Required]
		public string UserName { get; set; } = null!;
	}
}

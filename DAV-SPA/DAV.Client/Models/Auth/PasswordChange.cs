using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.Auth
{
	public class PasswordChange
	{
		[Required]
		public string UserName { get; set; } = null!;

		[Display(Name = "Current Password")]
		[Required]
		public string CurrentPassword { get; set; } = null!;

		[Required]
        [Display(Name = "New Password")]
        [MinLength(6, ErrorMessage ="Password should be at least 6 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$",
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string NewPassword { get; set; } = null!;

		[Display(Name ="Confirm Password")]
		[Required]
		[Compare(nameof(NewPassword), ErrorMessage = "Passwords don't match.")]
		public string ConfirmPassword { get; set; } = null!;
	}
	public class PasswordChangeSubmit
	{
		
		[Required]
		public string UserName { get; set; } = null!;

		[Display(Name = "Current Password")]
		[Required]
		public string CurrentPassword { get; set; } = null!;

		[Display(Name = "New Password")]
		[Required]
		[MinLength(6, ErrorMessage = "Password should be at least 6 characters long.")]
		public string NewPassword { get; set; } = null!;

	}
}

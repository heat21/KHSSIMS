using System.ComponentModel.DataAnnotations;

namespace DAV.Application.Dtos.Auth
{
	public class PasswordChangeDto
	{
		[Required]
		public string UserName { get; set; } = null!;

		[Display(Name = "Current Password")]
		[Required]
		public string CurrentPassword { get; set; } = null!;
		
		[Display(Name = "New Password")]
		[Required]
		[MinLength(6, ErrorMessage = "Password should be at least 6 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$",
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string NewPassword { get; set; } = null!;
	}
}


using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.Auth
{
	public class UserRegister : UserBase
	{
		[Required]
		[MinLength(6, ErrorMessage ="Password should be at least 6 characters long.")]
		public string Password { get; set; } = null!;
	}
}

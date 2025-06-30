using DAV.Client.Shared.ResourceFiles;
using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.Auth
{
	public class LoginDto
	{
		[Display(Name = nameof(Resource.UserName), ResourceType = typeof(Resource))]
		[Required(ErrorMessageResourceName = nameof(ValidationResource.UserNameIsRequired), ErrorMessageResourceType = typeof(ValidationResource))]
		public string? UserName { get; set; }

		[Display(Name = nameof(Resource.Password), ResourceType = typeof(Resource))]
		[Required(ErrorMessageResourceName = nameof(ValidationResource.PasswordIsRequired), ErrorMessageResourceType = typeof(ValidationResource))]
		public string? Password { get; set; }
	}
}


using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories.Auth;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAV.API.Controllers.Auth
{
	// [Authorize]
	[Route("api/initial")]
	[ApiController]
	public class InitialController : BaseController
	{
		private readonly IUserService _userService;
		private readonly IRoleService _roleService;
		private readonly IUserRoleService _userRoleService;
		private readonly IUserRepository _userRepository;

		public InitialController(IUserService userService, IRoleService roleService, IUserRoleService userRoleService, IUserRepository userRepository)
		{
			_userService = userService;
			_roleService = roleService;
			_userRoleService = userRoleService;
			_userRepository = userRepository;
			// SetUserClaims();
		}



		[HttpPost("seed")]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Seed()
		{
			var adminUser = new User
			{
				UserId = Guid.NewGuid().ToString(),
				CreatedBy = string.Empty,
				UserName = "admin",
				FirstName = "Admin",
				MiddleName = "Admin",
				LastName = "Admin",
				Email = "admin@gmail.com",
				Password = BCrypt.Net.BCrypt.HashPassword("123456")
			};
			var existingUser = await _userRepository.GetUserByUsername(adminUser.UserName);
			if (existingUser == null)
			{
				await _userRepository.CreateAsync(adminUser);

				await _roleService.Seed();
				var allRoles = await _roleService.GetAllRaw();
				List<UserRole> userRolesToAdd = new List<UserRole>();
				foreach (var role in allRoles)
				{
					var userRole = new UserRole
					{
						RoleId = role.RoleId,
						UserId = adminUser.UserId
					};
					userRolesToAdd.Add(userRole);
				}
				await _userRoleService.Create(userRolesToAdd);
			}
			var response = new ResultMessageDto { Message = "Operation completed.", IsSuccess = true };
			return CreatedAtRoute("", new { id = response.Id }, response);
		}
		[HttpPost("seed-roles")]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> SeedRoles()
		{
			var result = await _roleService.Seed();
			//var response = new ResultMessageDto { Message = "Operation completed.", IsSuccess = true };
			return CreatedAtRoute("", new { id = result.Id }, result);
		}


	}
}

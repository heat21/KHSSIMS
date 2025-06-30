
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAV.API.Controllers.Auth
{
	[Route("api/roles")]
	[ApiController]
	public class RoleController : BaseController
	{
		private readonly IRoleService _roleService;

		public RoleController(IRoleService userService)
		{
			_roleService = userService;
		}

		//[HttpGet("list")]
		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<RoleReadModel>), 200)]
		public async Task<IActionResult> GetAll()
		{
			try
			{
				var users = await _roleService.GetAllRaw();
				return Ok(users);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpGet("pageable")]
		[ProducesResponseType(typeof(ApiItemResponse<RoleReadModel>), 200)]
		public async Task<IActionResult> GetPageable([FromQuery] Pageable pageable)
		{
			try
			{
				var users = await _roleService.GetAll(pageable);
				return Ok(users);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		[HttpGet("{name}")]
		[ProducesResponseType(typeof(ApiItemResponse<RoleReadModel>), 200)]
		public async Task<IActionResult> GetById(string name)
		{
			try
			{
				var response = await _roleService.GetByName(name);

				return Ok(response);
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}

		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Post([FromBody] RoleEditDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest("Invalid data provided.");
			}
			try
			{
				var response = await _roleService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpPost("seed")]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Seed()
		{
			var response = await _roleService.Seed();
			return CreatedAtRoute("", new { id = response.Id }, response);
		}

		[HttpPatch]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Put([FromBody] RoleEditDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _roleService.Edit(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpDelete]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Delete(string name)
		{
			try
			{
				var response = await _roleService.Delete(name);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}

		}

	}
}

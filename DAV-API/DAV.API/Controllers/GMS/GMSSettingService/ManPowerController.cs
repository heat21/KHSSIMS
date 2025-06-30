using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.GMS;
using DAV.Application.Services.GMSServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using DAV.Application.Dtos.Settings;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.GMS
{
	[Route("api/man_Power")]
	[ApiController]
	public class ManPowerController : BaseController
	{
		private readonly IManPowerService _manPowerService;

		public ManPowerController(IManPowerService manPowerService)
		{
			SetUserClaims();
			_manPowerService = manPowerService;
		}



		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<ManPowerDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _manPowerService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<ManPowerDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _manPowerService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<ManPowerDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _manPowerService.GetById(id);

				return Ok(response);
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}


		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(ManPowerDto), 200)]
		public async Task<IActionResult> Post([FromBody] ManPowerDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _manPowerService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(ManPowerDto), 200)]
		public async Task<IActionResult> Put([FromBody] ManPowerDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _manPowerService.Edit(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpDelete]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				var response = await _manPowerService.Delete(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}

		}
	}
}

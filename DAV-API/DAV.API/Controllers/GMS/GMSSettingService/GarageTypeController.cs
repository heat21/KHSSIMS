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
	[Route("api/garage_Type")]
	[ApiController]
	public class GarageTypeController : BaseController
	{
		private readonly IGarageTypeService _garageTypeService;

		public GarageTypeController(IGarageTypeService garageTypeService)
		{
			SetUserClaims();
			_garageTypeService = garageTypeService;
		}



		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<GarageTypeDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _garageTypeService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<GarageTypeDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _garageTypeService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<GarageTypeDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _garageTypeService.GetById(id);

				return Ok(response);
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}


		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(MaterialDto), 200)]
		public async Task<IActionResult> Post([FromBody] GarageTypeDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _garageTypeService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(MaterialDto), 200)]
		public async Task<IActionResult> Put([FromBody] GarageTypeDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _garageTypeService.Edit(dto);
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
				var response = await _garageTypeService.Delete(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}

		}
	}
}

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
	[Route("api/Area_Work")]
	[ApiController]
	public class AreaofWorkController : BaseController
	{
		private readonly IAreaofWorkService _areaofWorkService;

		public AreaofWorkController(IAreaofWorkService areaofWorkService)
		{
			SetUserClaims();
			_areaofWorkService = areaofWorkService;
		}



		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<AreaofWorkDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _areaofWorkService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<AreaofWorkDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _areaofWorkService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<AreaofWorkDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _areaofWorkService.GetById(id);

				return Ok(response);
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}


		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(AreaofWorkDto), 200)]
		public async Task<IActionResult> Post([FromBody] AreaofWorkDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _areaofWorkService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(AreaofWorkDto), 200)]
		public async Task<IActionResult> Put([FromBody] AreaofWorkDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _areaofWorkService.Edit(dto);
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
				var response = await _areaofWorkService.Delete(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}

		}
	}
}

using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DAV.API.Controllers.VMS
{
	[Route("api/Vehicle-InspectionReason")]
	[ApiController]
	public class VehicleInspectionReasonController : BaseController
	{
		private readonly IVehicleInspectionReasonService _VehicleInspectionReasonService;

		public VehicleInspectionReasonController(IVehicleInspectionReasonService VehicleInspectionReasonService)
		{
			SetUserClaims();
			_VehicleInspectionReasonService = VehicleInspectionReasonService;
		}



		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<VehicleInspectionReasonDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _VehicleInspectionReasonService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<VehicleInspectionReasonDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _VehicleInspectionReasonService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<VehicleInspectionReasonDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _VehicleInspectionReasonService.GetById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}


		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(VehicleInspectionReasonDto), 200)]
		public async Task<IActionResult> Post([FromBody] VehicleInspectionReasonDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _VehicleInspectionReasonService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}


		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(VehicleInspectionReasonDto), 200)]
		public async Task<IActionResult> Put([FromBody] VehicleInspectionReasonDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _VehicleInspectionReasonService.Edit(dto);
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
				var response = await _VehicleInspectionReasonService.Delete(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}

		}
	}
}
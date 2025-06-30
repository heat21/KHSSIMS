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
    [Route("api/Vehicle-Transfer")]
    [ApiController]
    public class VehicleTrasferOutController : BaseController
    {
        private readonly IVehicleTransferOutService _VehicleTransferOutService;

        public VehicleTrasferOutController(IVehicleTransferOutService VehicleTransferOutService)
        {
            SetUserClaims();
			_VehicleTransferOutService = VehicleTransferOutService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleTransferOutDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehicleTransferOutService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleTransferOutDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehicleTransferOutService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleTransferOutDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehicleTransferOutService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(VehicleTransferOutDto), 200)]
		public async Task<IActionResult> Post([FromBody] VehicleTransferOutDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			if (dto == null)
			{
				return BadRequest("DTO cannot be null.");
			}

			try
			{
				var response = await _VehicleTransferOutService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, "Internal server error. Please try again later.");
			}
		}



		[HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleTransferOutDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleTransferOutDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleTransferOutService.Edit(dto);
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
                var response = await _VehicleTransferOutService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

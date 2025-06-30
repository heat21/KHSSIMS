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
    [Route("api/Vehicle-PriceEstimationReason")]
    [ApiController]
    public class VehiclePriceEstimationReasonController : BaseController
    {
        private readonly IVehiclePriceEstimationReasonService _VehiclePriceEstimationReasonService;

        public VehiclePriceEstimationReasonController(IVehiclePriceEstimationReasonService VehiclePriceEstimationReasonService)
        {
            SetUserClaims();
            _VehiclePriceEstimationReasonService = VehiclePriceEstimationReasonService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePriceEstimationReasonDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehiclePriceEstimationReasonService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehiclePriceEstimationReasonDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehiclePriceEstimationReasonService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePriceEstimationReasonDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehiclePriceEstimationReasonService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehiclePriceEstimationReasonDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehiclePriceEstimationReasonDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehiclePriceEstimationReasonService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehiclePriceEstimationReasonDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehiclePriceEstimationReasonDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehiclePriceEstimationReasonService.Edit(dto);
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
                var response = await _VehiclePriceEstimationReasonService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

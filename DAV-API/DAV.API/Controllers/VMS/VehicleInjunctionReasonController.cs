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
    [Route("api/Vehicle-InjunctionReason")]
    [ApiController]
    public class VehicleInjunctionReasonController : BaseController
    {
        private readonly IVehicleInjunctionReasonService _VehicleInjunctionReasonService;

        public VehicleInjunctionReasonController(IVehicleInjunctionReasonService VehicleInjunctionReasonService)
        {
            SetUserClaims();
            _VehicleInjunctionReasonService = VehicleInjunctionReasonService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInjunctionReasonDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _VehicleInjunctionReasonService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleInjunctionReasonDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _VehicleInjunctionReasonService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleInjunctionReasonDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _VehicleInjunctionReasonService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleInjunctionReasonDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehicleInjunctionReasonDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleInjunctionReasonService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                // Log the detailed error message including inner exception
                var innerExceptionMessage = ex.InnerException?.Message;
                var detailedErrorMessage = $"An error occurred while saving the entity changes. Details: {innerExceptionMessage}";
                // Ideally use a logging framework here
                Console.WriteLine(detailedErrorMessage);
                throw new Exception(detailedErrorMessage, ex);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleInjunctionReasonDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleInjunctionReasonDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _VehicleInjunctionReasonService.Edit(dto);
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
                var response = await _VehicleInjunctionReasonService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

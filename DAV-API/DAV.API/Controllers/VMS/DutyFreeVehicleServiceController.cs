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
    [Route("api/DutyFreeVehicle-Service")]
    [ApiController]
    public class DutyFreeVehicleServiceController : BaseController
    {
        private readonly IDutyFreeVehicleServiceService _DutyFreeVehicleServiceService;

        public DutyFreeVehicleServiceController(IDutyFreeVehicleServiceService DutyFreeVehicleServiceService)
        {
            SetUserClaims();
            _DutyFreeVehicleServiceService = DutyFreeVehicleServiceService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<DutyFreeVehicleServiceDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _DutyFreeVehicleServiceService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<DutyFreeVehicleServiceDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _DutyFreeVehicleServiceService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<DutyFreeVehicleServiceDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _DutyFreeVehicleServiceService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(DutyFreeVehicleServiceDto), 200)]
        public async Task<IActionResult> Post([FromBody] DutyFreeVehicleServiceDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _DutyFreeVehicleServiceService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(DutyFreeVehicleServiceDto), 200)]
        public async Task<IActionResult> Put([FromBody] DutyFreeVehicleServiceDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _DutyFreeVehicleServiceService.Edit(dto);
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
                var response = await _DutyFreeVehicleServiceService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

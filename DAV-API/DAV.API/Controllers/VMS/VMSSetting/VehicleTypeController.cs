using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Application.Dtos.Settings;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.VMS.VMSSetting
{
    [Route("api/Vehicle-Type")]
    [ApiController]
    public class VehicleTypeController : BaseController
    {
        private readonly IVehicleTypeService _vehicleTypeService;

        public VehicleTypeController(IVehicleTypeService vehicleTypeService)
        {
            SetUserClaims();
            _vehicleTypeService = vehicleTypeService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleTypeDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _vehicleTypeService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleTypeDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _vehicleTypeService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleTypeDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _vehicleTypeService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list/{vehiclePlateCategoryId}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleTypeDto>), 200)]
        public async Task<IActionResult> GetByServiceTypeId(int vehiclePlateCategoryId)
        {
           try
          {
                var response = (await _vehicleTypeService.GetList())
                   .Where(r => r.VehiclePlateCategoryId == vehiclePlateCategoryId);

                return Ok(response);
            }
           catch (Exception ex)
            {

               throw new Exception(ex.Message);
           }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleTypeDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehicleTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehicleTypeService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleTypeDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehicleTypeService.Edit(dto);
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
                var response = await _vehicleTypeService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

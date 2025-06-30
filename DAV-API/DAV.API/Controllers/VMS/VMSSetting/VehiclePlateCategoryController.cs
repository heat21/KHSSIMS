using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.VMS.VMSSetting
{
    [Route("api/Vehicle-PlateCategory")]
    [ApiController]
    public class VehiclePlateCategoryController : BaseController
    {
        private readonly IVehiclePlateCategoryService _vehiclePlateCategoryService;

        public VehiclePlateCategoryController(IVehiclePlateCategoryService vehiclePlateCategoryService)
        {
            SetUserClaims();
            _vehiclePlateCategoryService = vehiclePlateCategoryService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePlateCategoryDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _vehiclePlateCategoryService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehiclePlateCategoryDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _vehiclePlateCategoryService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehiclePlateCategoryDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _vehiclePlateCategoryService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        //[HttpGet("list/{vehicleTypeId}")]
        //[ProducesResponseType(typeof(ApiItemResponse<VehicleTypeDto>), 200)]
        //public async Task<IActionResult> GetByServiceTypeId(int vehicleTypeId)
        //{
        //    try
        //    {
        //        var response = (await _vehiclePlateCategoryService.GetList())
        //            .Where(r => r.VehicleTypeId == vehicleTypeId);

        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw new Exception(ex.Message);
        //    }
        //}


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehiclePlateCategoryDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehiclePlateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehiclePlateCategoryService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehiclePlateCategoryDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehiclePlateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehiclePlateCategoryService.Edit(dto);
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
                var response = await _vehiclePlateCategoryService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

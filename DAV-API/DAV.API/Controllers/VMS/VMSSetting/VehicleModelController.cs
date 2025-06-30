using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.VMSServices;

namespace DAV.API.Controllers.VMS.VMSSetting
{
    [Route("api/Vehicle-Model")]
    [ApiController]
    public class VehicleModelController : BaseController
    {
        private readonly IVehicleModelService _vehicleModelService;
        private readonly IVehicleInspectionService _vehicleInspectionService;

        public VehicleModelController(IVehicleModelService vehicleModelService, IVehicleInspectionService vehicleInspection)
        {
            SetUserClaims();
            _vehicleModelService = vehicleModelService;
            _vehicleInspectionService = vehicleInspection;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleModelDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _vehicleModelService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<VehicleModelDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _vehicleModelService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleModelDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _vehicleModelService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
		[HttpGet("list-by-id/{id}")]
		[ProducesResponseType(typeof(List<VehicleModelDto>), 200)]
		public async Task<IActionResult> GetListById(int id)
		{
			try
			{
				var response = await _vehicleModelService.GetListById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
        [HttpGet("list-by-name/{name}")]
		[ProducesResponseType(typeof(List<VehicleModelDto>), 200)]
		public async Task<IActionResult> GetListByName(string name)
		{
			try
			{
				var response = await _vehicleModelService.GetListByName(name);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleModelDto), 200)]
        public async Task<IActionResult> Post([FromBody] VehicleModelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehicleModelService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost("update-inspections")]
        [ProducesResponseType(typeof(ResultMessageDto), 204)]
        [ProducesResponseType(typeof(VehicleModelDto), 200)]
        public async Task<IActionResult> BatchUpdate([FromBody] VehicleModelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehicleModelService.BatchUpdateInspections(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(VehicleModelDto), 200)]
        public async Task<IActionResult> Put([FromBody] VehicleModelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _vehicleModelService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("paged-list-by-category")]
        [ProducesResponseType(typeof(ApiItemResponse<VehicleModelDto>), 200)]
        public async Task<IActionResult> GetPagedByCategory([FromQuery] Pageable pageable, int? VehiclemodelId, string? Model)
        {
            var response = await _vehicleModelService.GetAll(pageable, VehiclemodelId, Model);
            return Ok(response);
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _vehicleModelService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

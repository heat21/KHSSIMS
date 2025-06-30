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
    [Route("api/inspection-technician")]
    [ApiController]
    public class InspectionTechnicianController : BaseController
    {
        private readonly IInspectionTechnicianService _inspectionTechnicianService;

        public InspectionTechnicianController(IInspectionTechnicianService inspectionTechnicianService)
        {
            SetUserClaims();
            _inspectionTechnicianService = inspectionTechnicianService;
        }



        [HttpGet]

        [ProducesResponseType(typeof(ApiItemResponse<InspectionTechnicianDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _inspectionTechnicianService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<InspectionTechnicianDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _inspectionTechnicianService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<InspectionTechnicianDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _inspectionTechnicianService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectionTechnicianDto), 200)]
        public async Task<IActionResult> Post([FromBody] InspectionTechnicianDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectionTechnicianService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        [ProducesResponseType(typeof(InspectionTechnicianDto), 400)]
        public async Task<IActionResult> Put([FromBody] InspectionTechnicianDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return 400 BadRequest if the model state is invalid.
            }

            try
            {
                var response = await _inspectionTechnicianService.Edit(dto);

                // Return 200 OK with the updated dto.
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _inspectionTechnicianService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

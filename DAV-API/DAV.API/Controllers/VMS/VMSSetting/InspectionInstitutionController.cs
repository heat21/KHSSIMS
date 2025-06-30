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
    [Route("api/inspection-institution")]
    [ApiController]
    public class InspectionInstitutionController : BaseController
    {
        private readonly IInspectionInstitutionService _inspectionInstitutionService;

        public InspectionInstitutionController(IInspectionInstitutionService inspectionInstitutionService)
        {
            SetUserClaims();
            _inspectionInstitutionService = inspectionInstitutionService;
        }



        [HttpGet]

        [ProducesResponseType(typeof(ApiItemResponse<InspectionInstitutionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _inspectionInstitutionService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<InspectionInstitutionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _inspectionInstitutionService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<InspectionInstitutionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _inspectionInstitutionService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectionInstitutionDto), 200)]
        public async Task<IActionResult> Post([FromBody] InspectionInstitutionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectionInstitutionService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectionInstitutionDto), 200)]
        public async Task<IActionResult> Put([FromBody] InspectionInstitutionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectionInstitutionService.Edit(dto);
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
                var response = await _inspectionInstitutionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

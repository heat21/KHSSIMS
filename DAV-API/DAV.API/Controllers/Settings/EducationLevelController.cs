using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Application.Services.VMSServices;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.Settings;

namespace DAV.API.Controllers.Settings
{
    [Route("api/education-level")]
    [ApiController]
    public class EducationLevelController : BaseController
    {
        private readonly IEducationLevelService _EducationLevelService;

        public EducationLevelController(IEducationLevelService EducationLevelService)
        {
            SetUserClaims();
            _EducationLevelService = EducationLevelService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<EducationLevelDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _EducationLevelService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<EducationLevelDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _EducationLevelService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<EducationLevelDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _EducationLevelService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(EducationLevelDto), 200)]
        public async Task<IActionResult> Post([FromBody] EducationLevelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _EducationLevelService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(EducationLevelDto), 200)]
        public async Task<IActionResult> Put([FromBody] EducationLevelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _EducationLevelService.Edit(dto);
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
                var response = await _EducationLevelService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

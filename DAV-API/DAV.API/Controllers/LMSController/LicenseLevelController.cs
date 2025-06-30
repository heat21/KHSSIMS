using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/license-level")]
    [ApiController]
    public class LicenseLevelController : BaseController
    {
        private readonly ILicenseLevelService _LicenseLevelService;
        public LicenseLevelController(ILicenseLevelService LicenseLevelService)
        {
            SetUserClaims();
            _LicenseLevelService = LicenseLevelService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseLevelDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _LicenseLevelService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<LicenseLevelDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _LicenseLevelService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<LicenseLevelDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _LicenseLevelService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseLevelDto), 200)]
        public async Task<IActionResult> Post([FromBody] LicenseLevelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _LicenseLevelService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LicenseLevelDto), 200)]
        public async Task<IActionResult> Put([FromBody] LicenseLevelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _LicenseLevelService.Edit(dto);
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
                var response = await _LicenseLevelService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
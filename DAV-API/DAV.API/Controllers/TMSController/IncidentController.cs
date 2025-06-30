using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.TMSServices;
using DAV.Application.Dtos.TMS;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.TMSController
{
    [Route("api/incident")]
    [ApiController]
    public class IncidentController : BaseController
    {
        private readonly IncidentService _IncidentService;
        public IncidentController(IncidentService IncidentService)
        {
            SetUserClaims();
            _IncidentService = IncidentService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<IncidentDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _IncidentService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<IncidentDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _IncidentService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<IncidentDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _IncidentService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(IncidentDto), 200)]
        public async Task<IActionResult> Post([FromBody] IncidentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _IncidentService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(IncidentDto), 200)]
        public async Task<IActionResult> Put([FromBody] IncidentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _IncidentService.Edit(dto);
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
                var response = await _IncidentService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
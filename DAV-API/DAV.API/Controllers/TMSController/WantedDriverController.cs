using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.TMSServices;
using DAV.Application.Dtos.TMS;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.TMSController
{
    [Route("api/wanted-driver")]
    [ApiController]
    public class WantedDriverController : BaseController
    {
        private readonly IWantedDriverService _WantedDriverService;
        public WantedDriverController(IWantedDriverService WantedDriverService)
        {
            SetUserClaims();
            _WantedDriverService = WantedDriverService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<WantedDriverDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _WantedDriverService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<WantedDriverDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _WantedDriverService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<WantedDriverDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _WantedDriverService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(WantedDriverDto), 200)]
        public async Task<IActionResult> Post([FromBody] WantedDriverDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _WantedDriverService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(WantedDriverDto), 200)]
        public async Task<IActionResult> Put([FromBody] WantedDriverDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _WantedDriverService.Edit(dto);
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
                var response = await _WantedDriverService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
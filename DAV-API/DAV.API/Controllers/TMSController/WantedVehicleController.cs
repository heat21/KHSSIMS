using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.TMSServices;
using DAV.Application.Dtos.TMS;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.TMSController
{
    [Route("api/wanted-vehicle")]
    [ApiController]
    public class WantedVehicleController : BaseController
    {
        private readonly IWantedVehicleService _WantedVehicleService;
        public WantedVehicleController(IWantedVehicleService WantedVehicleService)
        {
            SetUserClaims();
            _WantedVehicleService = WantedVehicleService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<WantedVehicleDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _WantedVehicleService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<WantedVehicleDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _WantedVehicleService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<WantedVehicleDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _WantedVehicleService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(WantedVehicleDto), 200)]
        public async Task<IActionResult> Post([FromBody] WantedVehicleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _WantedVehicleService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(WantedVehicleDto), 200)]
        public async Task<IActionResult> Put([FromBody] WantedVehicleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _WantedVehicleService.Edit(dto);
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
                var response = await _WantedVehicleService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
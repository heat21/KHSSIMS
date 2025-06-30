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

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.Settings
{
    [Route("api/Zone")]
    [ApiController]
    public class ZoneController : BaseController
    {
        private readonly IZoneService _zoneService;

        public ZoneController(IZoneService zoneService)
        {
            SetUserClaims();
            _zoneService = zoneService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ZoneDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _zoneService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ZoneDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _zoneService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ZoneDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _zoneService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list/{regionId}")]
        [ProducesResponseType(typeof(ApiItemResponse<RegionDto>), 200)]
        public async Task<IActionResult> GetByRegionId(int regionId)
        {
            try
            {
                var response = (await _zoneService.GetList())
                    .Where(r => r.RegionId == regionId);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ZoneDto), 200)]
        public async Task<IActionResult> Post([FromBody] ZoneDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _zoneService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception )
            {
                throw;
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ZoneDto), 200)]
        public async Task<IActionResult> Put([FromBody] ZoneDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _zoneService.Edit(dto);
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
                var response = await _zoneService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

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
    [Route("api/Wereda")]
    [ApiController]
    public class WeredaController : BaseController
    {
        private readonly IWeredaService _WeredaService;

        public WeredaController(IWeredaService WeredaService)
        {
            SetUserClaims();
            _WeredaService = WeredaService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<WeredaDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _WeredaService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<WeredaDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _WeredaService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<WeredaDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _WeredaService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list/{zoneId}")]
        [ProducesResponseType(typeof(ApiItemResponse<WeredaDto>), 200)]
        public async Task<IActionResult> GetByZoneId(int zoneId)
        {
            try
            {
                var response = (await _WeredaService.GetList())
                    .Where(r => r.ZoneId == zoneId);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(WeredaDto), 200)]
        public async Task<IActionResult> Post([FromBody] WeredaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _WeredaService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(WeredaDto), 200)]
        public async Task<IActionResult> Put([FromBody] WeredaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _WeredaService.Edit(dto);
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
                var response = await _WeredaService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

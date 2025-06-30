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
    [Route("api/Kebele")]
    [ApiController]
    public class KebeleController : BaseController
    {
        private readonly IKebeleService _KebeleService;

        public KebeleController(IKebeleService KebeleService)
        {
            SetUserClaims();
            _KebeleService = KebeleService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<KebeleDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _KebeleService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<KebeleDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _KebeleService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<KebeleDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _KebeleService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list/{weredaId}")]
        [ProducesResponseType(typeof(ApiItemResponse<KebeleDto>), 200)]
        public async Task<IActionResult> GetByWeredaId(int weredaId)
        {
            try
            {
                var response = (await _KebeleService.GetList())
                    .Where(r => r.WeredaId == weredaId);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(KebeleDto), 200)]
        public async Task<IActionResult> Post([FromBody] KebeleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _KebeleService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(KebeleDto), 200)]
        public async Task<IActionResult> Put([FromBody] KebeleDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _KebeleService.Edit(dto);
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
                var response = await _KebeleService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

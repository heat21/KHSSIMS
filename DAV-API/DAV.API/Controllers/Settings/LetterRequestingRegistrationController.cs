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
    [Route("api/LetterRequesting-Registration")]
    [ApiController]
    public class LetterRequestingRegistrationController : BaseController
    {
        private readonly ILetterRequestingRegistrationService _LetterRequestingRegistrationService;

        public LetterRequestingRegistrationController(ILetterRequestingRegistrationService LetterRequestingRegistrationService)
        {
            SetUserClaims();
            _LetterRequestingRegistrationService = LetterRequestingRegistrationService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<LetterRequestingRegistrationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _LetterRequestingRegistrationService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<LetterRequestingRegistrationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _LetterRequestingRegistrationService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<LetterRequestingRegistrationDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _LetterRequestingRegistrationService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LetterRequestingRegistrationDto), 200)]
        public async Task<IActionResult> Post([FromBody] LetterRequestingRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _LetterRequestingRegistrationService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(LetterRequestingRegistrationDto), 200)]
        public async Task<IActionResult> Put([FromBody] LetterRequestingRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _LetterRequestingRegistrationService.Edit(dto);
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
                var response = await _LetterRequestingRegistrationService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DAV.API.Controllers.VMS
{
    [Route("api/Inspector_Registration")]
    [ApiController]
    public class InspectorRegistrationController : BaseController
    {
        private readonly IInspectorRegistrationService _inspectorRegistrationService;

        public InspectorRegistrationController(IInspectorRegistrationService inspectorRegistrationService)
        {
            SetUserClaims();
            _inspectorRegistrationService = inspectorRegistrationService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<InspectorRegistrationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _inspectorRegistrationService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<InspectorRegistrationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _inspectorRegistrationService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<InspectorRegistrationDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _inspectorRegistrationService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectorRegistrationDto), 200)]
        public async Task<IActionResult> Post([FromBody] InspectorRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectorRegistrationService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectorRegistrationDto), 200)]
        public async Task<IActionResult> Put([FromBody] InspectorRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectorRegistrationService.Edit(dto);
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
                var response = await _inspectorRegistrationService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

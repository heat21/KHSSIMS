using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.GlobalKSHSMSSettingService;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common.Pagination;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/promotion-policies")]
    public class PromotionPolicyController : ControllerBase
    {
        private readonly IPromotionPolicyService _service;
        private readonly IGlobalOperationLogService _log;

        public PromotionPolicyController(IPromotionPolicyService service,
            IGlobalOperationLogService globalOperationLogService)
        {
            _service = service;
            _log = globalOperationLogService;
        }

        //[HttpPost]
        //public async Task<ActionResult<ResultMessageDto>> Create(PromotionPolicyDto dto)
        //{
        //    var result = await _service.Create(dto);
        //    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        //}
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Post([FromBody] PromotionPolicyDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _service.Create(dto);

                // Log operation
                // await LogOperation($"Created academic year: {dto.Name}", Modules.Setting, "Academic Year Creation");

                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultMessageDto>> Update(int id, PromotionPolicyDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            return Ok(await _service.Edit(dto));
        }

        [HttpGet]
        public async Task<ActionResult<ApiItemResponse<PromotionPolicyDto>>> GetAll([FromQuery] Pageable pageable)
        {
            return Ok(await _service.GetAll(pageable));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiDetailResponse<PromotionPolicyDto>>> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        [HttpGet("list")]
        public async Task<ActionResult<IReadOnlyList<PromotionPolicyDto>>> GetList()
        {
            return Ok(await _service.GetList());
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultMessageDto>> Delete(int id)
        {
            return Ok(await _service.Delete(id));
        }

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus()
        {
            await _service.UpdatePromotionPolicyStatusAsync();
            return NoContent();
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<PromotionPolicyDto>>> GetAllPromotionPolicies()
        {
            return Ok(await _service.GetAllPromotionPolicysAsync());
        }
        private IActionResult HandleException(Exception ex)
        {
            // Custom exception handling logic
            return StatusCode(500, new ResultMessageDto
            {
                Message = "An error occurred while processing your request",
                // Error = ex.Message
            });
        }
    }
}
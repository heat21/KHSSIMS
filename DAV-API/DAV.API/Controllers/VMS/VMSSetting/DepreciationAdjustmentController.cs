using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.VMS.VMSSetting
{
    [Route("api/Depreciation-Adjustment")]
    [ApiController]
    public class DepreciationAdjustmentController : BaseController
    {
        private readonly IDepreciationAdjustmentService _depreciationAdjustmentService;

        public DepreciationAdjustmentController(IDepreciationAdjustmentService depreciationAdjustmentService)
        {
            SetUserClaims();
            _depreciationAdjustmentService = depreciationAdjustmentService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<DepreciationAdjustmentDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _depreciationAdjustmentService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<DepreciationAdjustmentDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _depreciationAdjustmentService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<DepreciationAdjustmentDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _depreciationAdjustmentService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(DepreciationAdjustmentDto), 200)]
        public async Task<IActionResult> Post([FromBody] DepreciationAdjustmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _depreciationAdjustmentService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(DepreciationAdjustmentDto), 200)]
        public async Task<IActionResult> Put([FromBody] DepreciationAdjustmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _depreciationAdjustmentService.Edit(dto);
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
                var response = await _depreciationAdjustmentService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

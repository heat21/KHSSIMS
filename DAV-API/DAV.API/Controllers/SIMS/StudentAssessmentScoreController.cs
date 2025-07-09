
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
namespace DAV.API.Controllers.SIMS
{
    [Tags(" Assessment")]
    [Route("api/assessment")]
    [ApiController]
    public class AssessmentController : BaseController
    {

        private readonly IAssessmentService _AssessmentService;
        public AssessmentController(IAssessmentService AssessmentService)
        {
            SetUserClaims();
			_AssessmentService = AssessmentService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<AssessmentDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _AssessmentService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<AssessmentDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _AssessmentService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<AssessmentDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _AssessmentService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AssessmentDto), 200)]
        public async Task<IActionResult> Post([FromBody] AssessmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _AssessmentService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AssessmentDto), 200)]
        public async Task<IActionResult> Put([FromBody] AssessmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _AssessmentService.Edit(dto);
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
                var response = await _AssessmentService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }




    }
}
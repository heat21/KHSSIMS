
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using Microsoft.EntityFrameworkCore;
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
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        public async Task<IActionResult> Post([FromBody] AssessmentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var response = await _AssessmentService.Create(dto);
                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (DbUpdateException dbEx) // Specific database exception
            {
                // Log full error including inner exception
              //  _logger.LogError(dbEx, "Database save failed: {Message}", dbEx.InnerException?.Message);

                return Problem(
                    title: "Database error",
                    detail: dbEx.InnerException?.Message,
                    statusCode: 500);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Unexpected error creating assessment");
                return Problem(
                    title: "Server error",
                    detail: "An unexpected error occurred",
                    statusCode: 500);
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
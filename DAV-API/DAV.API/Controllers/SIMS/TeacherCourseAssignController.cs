using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Dtos.SIMS.Assessment;

namespace DAV.API.Controllers.SIMS
{
    [Tags("Teacher Course Assign")]
    [Route("api/Teacher-Course-Assign")]
    [ApiController]
    public class TeacherCourseAssignController : BaseController
    {
        private readonly ITeacherCourseAssignService _teacherCourseAssignService;

        public TeacherCourseAssignController(ITeacherCourseAssignService teacherCourseAssignService)
        {
            SetUserClaims();
            _teacherCourseAssignService = teacherCourseAssignService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<TeacherCourseAssignDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _teacherCourseAssignService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<TeacherCourseAssignDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _teacherCourseAssignService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<TeacherCourseAssignDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _teacherCourseAssignService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TeacherCourseAssignDto), 200)]
        public async Task<IActionResult> Post([FromBody] TeacherCourseAssignDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var response = await _teacherCourseAssignService.Create(dto);
                return Ok(response); // Changed from CreatedAtRoute
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Create failed", details = ex.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TeacherCourseAssignDto), 200)]
        public async Task<IActionResult> Put([FromBody] TeacherCourseAssignDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var response = await _teacherCourseAssignService.Edit(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Update failed", details = ex.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _teacherCourseAssignService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Delete failed", details = ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}

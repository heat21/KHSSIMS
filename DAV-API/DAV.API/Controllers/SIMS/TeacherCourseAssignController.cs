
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
    [Tags(" Teacher Course Assign ")]
    [Route("api/Teacher-Course-Assign")]
    [ApiController]
    public class TeacherCourseAssignController : BaseController
    {

        private readonly ITeacherCourseAssignService _TeacherCourseAssignService;
        public TeacherCourseAssignController(ITeacherCourseAssignService TeacherCourseAssignService)
        {
            SetUserClaims();
            _TeacherCourseAssignService = TeacherCourseAssignService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<TeacherCourseAssignDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _TeacherCourseAssignService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<TeacherCourseAssignDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _TeacherCourseAssignService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<TeacherCourseAssignDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _TeacherCourseAssignService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TeacherCourseAssignDto), 200)]
        public async Task<IActionResult> Post([FromBody] TeacherCourseAssignDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _TeacherCourseAssignService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TeacherCourseAssignDto), 200)]
        public async Task<IActionResult> Put([FromBody] TeacherCourseAssignDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _TeacherCourseAssignService.Edit(dto);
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
                var response = await _TeacherCourseAssignService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }




    }
}
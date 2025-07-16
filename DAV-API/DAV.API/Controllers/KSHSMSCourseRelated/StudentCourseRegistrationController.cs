using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.KSHSMSCourseRelated.DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services;
using DAV.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Controllers
{
    [Tags("Course Enrollment")]
    [ApiController]
    [Route("api/student-course-registrations")]
    public class StudentCourseRegistrationController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public StudentCourseRegistrationController(IRegistrationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<RegistrationResult>> Register([FromBody] StudentRegistrationRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _service.RegisterStudentAsync(dto);
            return result.Success
                ? CreatedAtAction(nameof(GetCourses), new { gradeLevel = dto.GradeLevel }, result)
                : BadRequest(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiItemResponse<RegistrationListItemDto>>> GetAllRegistrations()
        {
            var registrations = await _service.GetAllRegistrationsAsync();
            return Ok((registrations));
            
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiItemResponse<RegistrationDetailsDto>>> GetRegistrationDetails(int id)
        {
            var registration = await _service.GetRegistrationDetailsAsync(id);
            if (registration == null)
            {
                return NotFound();
            }
            return Ok((registration));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegistration(int id)
        {
            var result = await _service.DeleteRegistrationAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("semesters")]
        public async Task<ActionResult<List<SemesterDto>>> GetAvailableSemesters()
        {
            var semesters = await _service.GetAvailableSemestersAsync();
            return Ok(semesters);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<RegistrationDetailsDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllRegistrationsAsync();
            return Ok(response);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiItemResponse<RegistrationDetailsDto>>> UpdateRegistration(
      int id,
      [FromBody] StudentRegistrationRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //if (id != dto.StudentBioId)
            //{
            //    return BadRequest("ID mismatch");
            //}

            var result = await _service.UpdateRegistrationAsync(dto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            // Return updated registration details
            var updatedRegistration = await _service.GetRegistrationDetailsAsync(id);
            return Ok(updatedRegistration);
        }
        [HttpGet("student/{studentBioId}/semester/{semesterId}")]
        public async Task<ActionResult<StudentCourseRegistrationDto>> GetRegisteredCoursesWithDetails(int studentBioId, int semesterId)
        {
            try
            {
                var result = await _service.GetRegisteredCoursesWithDetailsAsync(studentBioId, semesterId);

                if (result == null || result.RegisteredCourses.Count == 0)
                {
                    return NotFound("No registered courses found for this student and semester");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        public class StudentCourseRegistrationDto
        {
            public int Id { get; set; }
            public int StudentBioId { get; set; }
            public string StudentFullName { get; set; }
            public int SemesterId { get; set; }
            public string SemesterName { get; set; }
            public List<RegisteredCourseDto> RegisteredCourses { get; set; } = new();
        }

        public class RegisteredCourseDto
        {
            public int CurriculumCourseId { get; set; }
            public string CourseName { get; set; }
            public int GradeLevel { get; set; }
            public string Status { get; set; }
        }
        [HttpGet("courses/{gradeLevel}")]
        public async Task<ActionResult<List<CurriculumCourseDto>>> GetCourses(int gradeLevel)
        {
            return Ok(await _service.GetCoursesByGradeLevelAsync(gradeLevel));
        }
    }
}
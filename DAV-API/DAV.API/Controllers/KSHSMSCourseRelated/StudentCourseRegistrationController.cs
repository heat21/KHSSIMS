using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Services;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.GlobalKSHSMSSettingService;
using DAV.Application.Services.VMSServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Application.Dtos.KSHSMSCourseRelated;
// StudentCourseRegistrationController.cs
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

        [HttpGet("courses/{gradeLevel}")]
        public async Task<ActionResult<List<CurriculumCourseDto>>> GetCourses(int gradeLevel)
        {
            return Ok(await _service.GetCoursesByGradeLevelAsync(gradeLevel));
        }
    }
}


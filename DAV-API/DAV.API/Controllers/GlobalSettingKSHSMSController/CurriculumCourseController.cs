// CurriculumCoursesController.cs
using DAV.Application.Common;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Services.GlobalKSHSMSSettingService;
using DAV.Domain.Common.Pagination;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/Course")]
    public class CurriculumCoursesController : ControllerBase
    {
        private readonly ICurriculumCourseService _service;

        public CurriculumCoursesController(ICurriculumCourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Page<CurriculumCourseDto>>> GetPaged([FromQuery] Pageable pageable)
        {
            return Ok(await _service.GetPagedCoursesAsync(pageable));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CurriculumCourseDto>> GetById(int id)
        {
            return Ok(await _service.GetCourseByIdAsync(id));
        }

        [HttpGet("by-grade/{gradeLevel}")]
        public async Task<ActionResult<IEnumerable<CurriculumCourseDto>>> GetByGrade(int gradeLevel)
        {
            return Ok(await _service.GetCoursesByGradeAsync(gradeLevel));
        }


        [HttpPost]
        public async Task<ActionResult<CurriculumCourseDto>> Create(CurriculumCourseDto dto)
        {
            var created = await _service.CreateCourseAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CurriculumCourseDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            await _service.UpdateCourseAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteCourseAsync(id);
            return NoContent();
        }

        [HttpGet("grouped-by-grade")]
        public async Task<ActionResult<IEnumerable<CurriculumCoursesByGradeDto>>> GetGroupedByGrade()
        {
            return Ok(await _service.GetCoursesGroupedByGradeAsync());
        }



        [HttpPost("bulk")]
        public async Task<IActionResult> BulkCreate([FromBody] BulkCreateCoursesRequest request)
        {
            try
            {
                await _service.BulkCreateCoursesAsync(
                    request.GradeLevel,
                  
                    request.SubjectNames,
                    request.PeriodAllotmentsPerWeek);

                return Ok(new
                {
                    Message = $"{request.SubjectNames.Count} subjects added successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Failed to add subjects",
                    Error = ex.Message
                });
            }
        }
        [HttpPut("bulk-update")]
        public async Task<IActionResult> BulkUpdate([FromBody] List<CurriculumCourseDto> courses)
        {
            try
            {
                await _service.BulkUpdateCoursesAsync(courses);
                return Ok(new
                {
                    Message = $"{courses.Count} subjects updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Failed to update subjects",
                    Error = ex.Message
                });
            }
        }


        public class BulkCreateCoursesRequest
        {
            public int GradeLevel { get; set; }
            public List<string> SubjectNames { get; set; }
            public List<int> PeriodAllotmentsPerWeek { get; set; } // Renamed from creditHours for consistency

        }
    }
}
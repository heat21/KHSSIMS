using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.WebAPI.Controllers
{
    [Route("api/sections")]
    [ApiController]
    public class SectionController : ControllerBase
    {
        private readonly ISectionService _service;
        private readonly IMapper _mapper;

        public SectionController(ISectionService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<ApiDetailResponse<List<SectionDto>>>> GetAll()
        {
            try
            {
                var sections = await _service.GetAllAsync();
                return Ok(new ApiDetailResponse<List<SectionDto>>
                {
                    Data = sections,
                    Success = true,
                    Message = "Sections retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiDetailResponse<List<SectionDto>>
                {
                    Data = null,
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SectionDto>> GetById(int id)
        {
            try
            {
                var section = await _service.GetByIdAsync(id);
                if (section == null)
                    return NotFound(new ApiResponse { Succeeded = false, Message = "Section not found" });

                return Ok(section);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("class/{classId}")]
        public async Task<ActionResult<List<SectionDto>>> GetByClass(int classId)
        {
            try
            {
                var sections = await _service.GetByClassAsync(classId);
                return Ok(sections);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("semester/{semesterId}")]
        public async Task<ActionResult<List<SectionDto>>> GetBySemester(int semesterId)
        {
            try
            {
                var sections = await _service.GetBySemesterAsync(semesterId);
                return Ok(sections);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<CreateSectionDto>> Create([FromBody] CreateSectionDto dto)
        {
            try
            {
                var createdSection = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = createdSection.Id }, createdSection);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse { Succeeded = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }
        [HttpGet("api/sections/available")]
        //public async Task<ActionResult<List<SectionDto>>> GetAvailableSections([FromQuery] int gradeLevel)
        //{
        //    try
        //    {
        //        var sections = await _service.GetAvailableByGradeLevelAsync(gradeLevel);
        //        return Ok(sections.Select(s => new SectionDto
        //        {
        //            Id = s.Id,
        //            Name = s.Name,
        //            Class = s.Class.Name,
        //            ClassId = s.ClassId,
        //            Capacity = s.Capacity,
        //            //CurrentStudents = s.StudentSections.Count
        //        }).ToList());
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = ex.Message });
        //    }
        //}
        [HttpPut("{id}")]
        public async Task<ActionResult<SectionDto>> Update(int id, [FromBody] SectionDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest(new ApiResponse { Succeeded = false, Message = "ID mismatch" });

                var updatedSection = await _service.UpdateAsync(id, dto);
                return Ok(updatedSection);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse { Succeeded = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }
        [HttpGet("minimal")]
        public async Task<ActionResult<List<SectionMinimalDto>>> GetMinimal()
        {
            try
            {
                // Use the repository instead of direct context access
                var sections = await _service.GetAllMinimalAsync();
                return Ok(sections);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (!result.Succeeded)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                });
            }
        }
    }
}
using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Services;
using DAV.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.WebAPI.Controllers
{
    [Route("api/classes")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _service;
        private readonly IMapper _mapper;

        public ClassController(IClassService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClassDto>>> GetAll()
        {
            try
            {
                var classes = await _service.GetAllAsync();
                return Ok(classes);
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

        [HttpGet("{id}")]
        public async Task<ActionResult<ClassDto>> GetById(int id)
        {
            try
            {
                var classDto = await _service.GetByIdAsync(id);
                if (classDto == null)
                    return NotFound(new ApiResponse { Succeeded = false, Message = "Class not found" });

                return Ok(classDto);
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

        [HttpGet("grade-level/{gradeLevel}")]
        public async Task<ActionResult<List<ClassDto>>> GetByGradeLevel(GradeLevel gradeLevel)
        {
            try
            {
                var classes = await _service.GetByGradeLevelAsync(gradeLevel);
                return Ok(classes);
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
        public async Task<ActionResult<ClassDto>> Create([FromBody] ClassDto dto)
        {
            try
            {
                var createdClass = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = createdClass.Id }, createdClass);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse { Succeeded = false, Message = ex.Message });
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

        [HttpPut("{id}")]
        public async Task<ActionResult<ClassDto>> Update(int id, [FromBody] ClassDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest(new ApiResponse { Succeeded = false, Message = "ID mismatch" });

                var updatedClass = await _service.UpdateAsync(id, dto);
                return Ok(updatedClass);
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
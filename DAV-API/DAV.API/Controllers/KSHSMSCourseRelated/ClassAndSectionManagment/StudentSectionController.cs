using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.WebAPI.Controllers
{
    [Route("api/student-sections")]
    [ApiController]
    public class StudentSectionController : ControllerBase
    {
        private readonly IStudentSectionService _service;
        private readonly IMapper _mapper;

        public StudentSectionController(IStudentSectionService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<StudentSectionDto>>> GetAll()
        {
            try
            {
                // If you implement GetAll in service:
                // return Ok(await _service.GetAllAsync());
                return Ok(new List<StudentSectionDto>());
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
        public async Task<ActionResult<StudentSectionDto>> GetById(int id)
        {
            try
            {
                var section = await _service.GetBySectionAsync(id);
                if (section == null || section.Count == 0)
                    return NotFound(new ApiResponse { Succeeded = false, Message = "Student section not found" });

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

        [HttpGet("student/{studentBioId}")]
        public async Task<ActionResult<List<StudentSectionDto>>> GetByStudent(int studentBioId)
        {
            try
            {
                var result = await _service.GetByStudentAsync(studentBioId);
                return Ok(result);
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

        [HttpPost("enroll")]
        public async Task<ActionResult<StudentSectionDto>> Enroll([FromBody] StudentSectionDto dto)
        {
            try
            {
                var result = await _service.EnrollStudentAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse { Succeeded = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse { Succeeded = false, Message = ex.Message });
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

        [HttpPut("{id}/transfer")]
        public async Task<ActionResult<StudentSectionDto>> Transfer(int id, [FromBody] StudentSectionDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest(new ApiResponse { Succeeded = false, Message = "ID mismatch" });

                var result = await _service.TransferStudentAsync(id, dto);
                return Ok(result);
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

        [HttpPut("{id}/graduate")]
        public async Task<ActionResult<ApiResponse>> Graduate(int id)
        {
            try
            {
                var result = await _service.GraduateStudentAsync(id);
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
        [HttpGet]
        public async Task<ActionResult<PagedResponse<StudentSectionDto>>> GetAll(
           [FromQuery] string status,
           [FromQuery] int? studentBioId,
           [FromQuery] DateTime? dateFrom,
           [FromQuery] DateTime? dateTo,
           [FromQuery] int page = 1,
           [FromQuery] int pageSize = 10,
           [FromQuery] string sortColumn = "Id",
           [FromQuery] string sortDirection = "asc")
        {
            var result = await _service.GetAllAsync(
                status, studentBioId, dateFrom, dateTo,
                sortColumn, sortDirection, page, pageSize);

            if (!result.Succeeded)
                return StatusCode(500, result);

            return Ok(result);
        }

        [HttpPost("bulk/graduate")]
        public async Task<ActionResult<ApiResponse>> BulkGraduate([FromBody] List<int> ids)
        {
            var result = await _service.BulkGraduateAsync(ids);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }

        [HttpPost("bulk/transfer")]
        public async Task<ActionResult<ApiResponse>> BulkTransfer([FromBody] BulkTransferRequest request)
        {
            var result = await _service.BulkTransferAsync(request.StudentSectionIds, request.NewSectionId);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
    }

    public class BulkTransferRequest
    {
        public List<int> StudentSectionIds { get; set; }
        public int NewSectionId { get; set; }
    }
        //[HttpDelete("{id}")]
        //public async Task<ActionResult<ApiResponse>> Delete(int id)
        //{
        //    try
        //    {
        //        // If you implement Delete in service:
        //        // var result = await _service.DeleteAsync(id);
        //        // return result.Succeeded ? Ok(result) : BadRequest(result);
        //        //return Ok(new ApiResponse { Succeeded = true, Message = "Not implemented" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new ApiResponse
        //        {
        //            Succeeded = false,
        //            Message = ex.Message
        //        });
        //    }
        //}
    }


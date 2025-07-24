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
using OfficeOpenXml;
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
        public async Task<ActionResult<PagedResponse<StudentSectionListDto>>> GetAll(
     [FromQuery] string? status,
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

        [HttpPost("bulk/graduate")]
        public async Task<ActionResult<ApiResponse>> BulkGraduate([FromBody] List<int> ids)
        {
            var result = await _service.BulkGraduateAsync(ids);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var items = await _service.GetAllForExportAsync();
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("StudentSections");

                    // Headers
                    worksheet.Cells[1, 1].Value = "Student ID";
                    worksheet.Cells[1, 2].Value = "Student Name";
                    worksheet.Cells[1, 3].Value = "Gender";
                    worksheet.Cells[1, 4].Value = "Section";
                    worksheet.Cells[1, 5].Value = "Grade Level";
                    worksheet.Cells[1, 6].Value = "Enrollment Date";
                    worksheet.Cells[1, 7].Value = "Status";

                    // Data
                    for (int i = 0; i < items.Count; i++)
                    {
                        worksheet.Cells[i + 2, 1].Value = items[i].StudentBioId;
                        worksheet.Cells[i + 2, 2].Value = items[i].StudentName;
                        worksheet.Cells[i + 2, 3].Value = items[i].Gender;
                        worksheet.Cells[i + 2, 4].Value = items[i].SectionName;
                        worksheet.Cells[i + 2, 5].Value = items[i].GradeLevel;
                        worksheet.Cells[i + 2, 6].Value = items[i].EnrollmentDate.ToString("yyyy-MM-dd");
                        worksheet.Cells[i + 2, 7].Value = items[i].Status;
                    }

                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return File(stream,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"StudentSections_{DateTime.Now:yyyyMMdd}.xlsx");
                }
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

        [HttpPost("bulk/transfer")]
        public async Task<ActionResult<ApiResponse>> BulkTransfer([FromBody] BulkTransferRequest request)
        {
            var result = await _service.BulkTransferAsync(request.StudentSectionIds, request.NewSectionId);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        [HttpGet("assignment-data/{gradeLevel}")]
        public async Task<ActionResult<AssignmentDataDto>> GetAssignmentData(int gradeLevel)
        {
            var result = await _service.GetAssignmentDataAsync(gradeLevel);
            return Ok(result);
        }

        [HttpPost("manual-assign")]
        public async Task<ActionResult<ApiResponse>> ManualAssignStudents(
     [FromBody] List<StudentSectionDto> assignments) // Remove any [FromRoute] or [FromQuery] attributes
        {
            var result = await _service.ManualAssignStudentsAsync(assignments);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.Succeeded ? Ok(result) : BadRequest(result);
        }

        [HttpPost("distribute-randomly/{gradeLevel}")]
        public async Task<ActionResult<ApiResponse>> DistributeStudentsRandomly(int gradeLevel)
        {
            try
            {
                var result = await _service.DistributeStudentsRandomlyAsync(gradeLevel);
                return result.Succeeded ? Ok(result) : BadRequest(result);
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

    public class BulkTransferRequest
    {
        public List<int> StudentSectionIds { get; set; }
        public int NewSectionId { get; set; }
    }
}
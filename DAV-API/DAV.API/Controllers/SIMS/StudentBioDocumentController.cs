using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;

using DAV.Application.Services.GMSServices;
using DAV.Domain.Common.Pagination;

using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using Microsoft.AspNetCore.StaticFiles;
using System.Net;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.GMS
{

    // For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

    namespace DAV.API.Controllers.GMS

    {
        [Tags("Student Bio Document Attachment")]
        [Route("api/student-document")]
        [ApiController]
        public class StudentBioDocumentController : BaseController
        {
            private readonly IStudentBioDocumentService _StudentBioDocumentService;

            public StudentBioDocumentController(IStudentBioDocumentService StudentBioDocumentService)
            {
                SetUserClaims();
                _StudentBioDocumentService = StudentBioDocumentService;
            }

            [HttpGet]
            [ProducesResponseType(typeof(ApiItemResponse<StudentBioDocumentDto>), 200)]
            public async Task<IActionResult> Get([FromQuery] Pageable pageable)
            {
                var response = await _StudentBioDocumentService.GetAll(pageable);
                return Ok(response);
            }

            [HttpGet("list")]
            [ProducesResponseType(typeof(List<StudentBioDocumentDto>), 200)]
            public async Task<IActionResult> GetAll()
            {
                var response = await _StudentBioDocumentService.GetList();
                return Ok(response);
            }

            

            [HttpGet("list/{StudentBioId}")]
            [ProducesResponseType(typeof(ApiItemResponse<StudentBioDocumentDto>), 200)]
            public async Task<IActionResult> GetListByVehicleRegistrationId(int studentBioDocumentId)
            {
                try
                {
                    var response = (await _StudentBioDocumentService.GetList())
                        .Where(r => r.StudentBioDocumentId == studentBioDocumentId);

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            [HttpPost]
            [ProducesResponseType(typeof(ResultMessageDto), 201)]
            [ProducesResponseType(typeof(StudentBioDocumentDto), 200)]
            public async Task<IActionResult> Post([FromForm] StudentBioDocumentDto dto)
            {
                if (dto.File == null || dto.File.Length == 0)
                {
                    return BadRequest("No file uploaded.");
                }
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                try
                {
                    var rootPath = Directory.GetCurrentDirectory();
                    var uploadsFolder = Path.Combine(rootPath, $"uploads\\StudentDocument\\{dto.StudentBioDocumentId}");


                    // Create the uploads folder if it doesn't exist
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Construct the file path
                    var filePath = Path.Combine(uploadsFolder, dto.File.FileName);

                    // Save the uploaded file to the specified path
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.File.CopyToAsync(stream);
                    }

                    // Update the DTO with file details
                    dto.FilePath = filePath;
                    dto.FileSize = dto.File.Length;
                    dto.FileName = dto.File.FileName;

                    dto.ContentType = GetContentType(dto.File.FileName);

                    // Assign AttachmentDocumentType based on the selected value from the UI
                    dto.StudentBioDocumentTypes = dto.StudentBioDocumentTypes;

                    // Call the service method to create the file attachment
                    var response = await _StudentBioDocumentService.Create(dto);

                    // Return a CreatedAtRoute response with the created resource ID
                    return CreatedAtRoute("", new { id = response.Id }, response);
                }
                catch (Exception ex)
                {
                    // Handle exceptions and return appropriate error response
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
                }
            }
            [HttpGet("download")]
            public async Task<IActionResult> DownloadFile([FromQuery] string filePath)
            {
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                return File(fileBytes, "application/octet-stream", Path.GetFileName(filePath));
            }


         
            [HttpGet("open/{StudentBioDocumentId:int}")]
            public async Task<IActionResult> OpenFile(int StudentBioDocumentId)
            {
                try
                {
                    var response = await _StudentBioDocumentService.GetById(StudentBioDocumentId);
                    var StudentBioDocument = response.Data;

                    if (StudentBioDocument == null)
                        return NotFound($"File with ID {StudentBioDocumentId} not found.");

                    if (string.IsNullOrEmpty(StudentBioDocument.FilePath) || !System.IO.File.Exists(StudentBioDocument.FilePath))
                        return NotFound($"File not found: {StudentBioDocument.FilePath}");

                    var contentType = GetContentType(StudentBioDocument.FilePath);
                    var stream = new FileStream(StudentBioDocument.FilePath, FileMode.Open, FileAccess.Read);

                    // Ensure browser attempts to open the file inline (not download it)
                    Response.Headers["Content-Disposition"] = "inline; filename=" + Path.GetFileName(StudentBioDocument.FilePath);
                    return new FileStreamResult(stream, contentType);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error opening file: {ex.Message}");
                    return StatusCode(500, "Error opening file");
                }
            }



            // Helper method to determine content type based on file extension
            private string GetContentType(string fileName)
            {
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fileName, out var contentType))
                {
                    contentType = "application/octet-stream";
                }
                return contentType;
            }

            [HttpPut]
            [ProducesResponseType(typeof(ResultMessageDto), 201)]
            [ProducesResponseType(typeof(StudentBioDocumentDto), 200)]
            public async Task<IActionResult> Put([FromBody] StudentBioDocumentDto dto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                try
                {
                    var response = await _StudentBioDocumentService.Edit(dto);
                    return CreatedAtRoute("", new { id = response.Id }, response);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            [HttpDelete("{StudentBioDocumentId}")]
            [ProducesResponseType(typeof(ResultMessageDto), 201)]
            public async Task<IActionResult> Delete(int StudentBioDocumentId)
            {
                try
                {
                    // Assuming you have a service that handles file attachment operations
                    var deleted = await _StudentBioDocumentService.Delete(StudentBioDocumentId);

                    if (deleted != null)
                    {
                        return NoContent(); // 204 No Content if deletion is successful
                    }
                    else
                    {
                        return NotFound(); // 404 Not Found if file attachment with given ID not found
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}"); // Handle other exceptions
                }
            }

        }
    }
}

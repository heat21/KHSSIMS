using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.GMS;
using DAV.Application.Services.GMSServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using Microsoft.AspNetCore.StaticFiles;
using System.Net;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.GMS
{

    // For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

    namespace DAV.API.Controllers.GMS
    {
        [Route("api/training-center-attachment")]
        [ApiController]
        public class TrainingCeterFileAttachmentController : BaseController
        {
            private readonly ITrainingCenterFileAttachmentService _TrainingCenterFileAttachmentService;

            public TrainingCeterFileAttachmentController(ITrainingCenterFileAttachmentService TrainingCenterFileAttachmentService)
            {
                SetUserClaims();
                _TrainingCenterFileAttachmentService = TrainingCenterFileAttachmentService;
            }

            [HttpGet]
            [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterFileAttachmentDto>), 200)]
            public async Task<IActionResult> Get([FromQuery] Pageable pageable)
            {
                var response = await _TrainingCenterFileAttachmentService.GetAll(pageable);
                return Ok(response);
            }

            [HttpGet("list")]
            [ProducesResponseType(typeof(List<TrainingCenterFileAttachmentDto>), 200)]
            public async Task<IActionResult> GetAll()
            {
                var response = await _TrainingCenterFileAttachmentService.GetList();
                return Ok(response);
            }

        

            [HttpGet("list/{vehicleRegistrationId}")]
            [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterFileAttachmentDto>), 200)]
            public async Task<IActionResult> GetListByVehicleRegistrationId(int vehicleRegistrationId)
            {
                try
                {
                    var response = (await _TrainingCenterFileAttachmentService.GetList())
                        .Where(r => r.TrainingCenterRegistrationId == vehicleRegistrationId);

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }



            [HttpPost]
            [ProducesResponseType(typeof(ResultMessageDto), 201)]
            [ProducesResponseType(typeof(TrainingCenterFileAttachmentDto), 200)]
            public async Task<IActionResult> Post([FromForm] TrainingCenterFileAttachmentDto dto)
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
                    var uploadsFolder = Path.Combine(rootPath, $"uploads\\TCR\\{dto.TrainingCenterRegistrationId}");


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
                    dto.TcAttachmentDocumentTypes = dto.TcAttachmentDocumentTypes;

                    // Call the service method to create the file attachment
                    var response = await _TrainingCenterFileAttachmentService.Create(dto);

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

            [HttpGet("open/{GarageFileAttachmentId:int}")]
            public async Task<IActionResult> OpenFile(int GarageFileAttachmentId)
            {
                try
                {
                    var response = await _TrainingCenterFileAttachmentService.GetById(GarageFileAttachmentId);
                    var GarageFileAttachment = response.Data;

                    if (GarageFileAttachment == null)
                        return NotFound($"File with ID {GarageFileAttachmentId} not found.");

                    if (string.IsNullOrEmpty(GarageFileAttachment.FilePath) || !System.IO.File.Exists(GarageFileAttachment.FilePath))
                        return NotFound($"File not found: {GarageFileAttachment.FilePath}");

                    var contentType = GetContentType(GarageFileAttachment.FilePath);
                    var stream = new FileStream(GarageFileAttachment.FilePath, FileMode.Open, FileAccess.Read);

                    // Ensure browser attempts to open the file inline (not download it)
                    Response.Headers["Content-Disposition"] = "inline; filename=" + Path.GetFileName(GarageFileAttachment.FilePath);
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
                    contentType = "application/octet-stream"; // Default content type
                }
                return contentType;
            }

            [HttpPut]
            [ProducesResponseType(typeof(ResultMessageDto), 201)]
            [ProducesResponseType(typeof(TrainingCenterFileAttachmentDto), 200)]
            public async Task<IActionResult> Put([FromBody] TrainingCenterFileAttachmentDto dto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                try
                {
                    var response = await _TrainingCenterFileAttachmentService.Edit(dto);
                    return CreatedAtRoute("", new { id = response.Id }, response);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            //[HttpDelete]
            //[ProducesResponseType(typeof(ResultMessageDto), 201)]
            //public async Task<IActionResult> Delete(int id)
            //{
            //    try
            //    {
            //        var response = await _GarageFileAttachmentService.Delete(id);
            //        return Ok(response);
            //    }
            //    catch (Exception ex)
            //    {
            //        throw new Exception(ex.Message);
            //    }

            //}
            [HttpDelete("{GarageFileAttachmentId}")]
            [ProducesResponseType(typeof(ResultMessageDto), 201)]
            public async Task<IActionResult> Delete(int GarageFileAttachmentId)
            {
                try
                {
                    // Assuming you have a service that handles file attachment operations
                    var deleted = await _TrainingCenterFileAttachmentService.Delete(GarageFileAttachmentId);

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

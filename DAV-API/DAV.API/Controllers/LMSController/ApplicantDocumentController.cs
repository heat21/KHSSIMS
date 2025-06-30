using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging; // Add this namespace for ILogger
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.VMS;
using Microsoft.AspNetCore.StaticFiles;
using System.Net;
using DAV.Application.Services.ApplicantServices;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using static DAV.Domain.Models.VMS.VehicleRegistration;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DAV.Domain.Models.Auth;
using Serilog;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices;

namespace DAV.API.Controllers.LMSController
{
	[Route("api/applicant-document")]
	[ApiController]
	public class ApplicantDocumentController : BaseController
	{
		private readonly IApplicantDocumentService _ApplicantDocumentService;
		private readonly ILogger<ApplicantDocumentController> _logger; // Inject ILogger
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        public ApplicantDocumentController(
			IApplicantDocumentService ApplicantDocumentService,
			ILogger<ApplicantDocumentController> logger, IUserService user, IGlobalOperationLogService globalOperationLogService) // Inject ILogger
		{
			SetUserClaims();
			_ApplicantDocumentService = ApplicantDocumentService;
			_logger = logger;
            _log = globalOperationLogService;
            _user = user;// Initialize logger
        }

		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<ApplicantDocumentDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			try
			{
				var response = await _ApplicantDocumentService.GetAll(pageable);
				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching applicant documents: {Message}", ex.Message);
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error fetching applicant documents: {ex.Message}");
			}
		}

		[HttpGet("list")]
		[ProducesResponseType(typeof(List<ApplicantDocumentDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			try
			{
				var response = await _ApplicantDocumentService.GetList();
				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching all applicant documents: {Message}", ex.Message);
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error fetching all applicant documents: {ex.Message}");
			}
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<ApplicantDocumentDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var response = await _ApplicantDocumentService.GetById(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching applicant document by ID: {Message}", ex.Message);
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error fetching applicant document by ID: {ex.Message}");
			}
		}

		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(ApplicantDocumentDto), 200)]
		public async Task<IActionResult> Post([FromForm] ApplicantDocumentDto dto)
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
				var uploadsFolder = Path.Combine(rootPath, $"uploads/applicant/{dto.ApplicantId}");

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

				// Call the service method to create the file attachment
				var response = await _ApplicantDocumentService.Create(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                if (user == null)
                {
                    return BadRequest(new { Message = "User not found." });
                }

                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User created new Applicant Document with this Id {dto.ApplicantId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Registration in License Managment"
                });
                // Return a CreatedAtRoute response with the created resource ID
                return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				// Log the exception using ILogger
				_logger.LogError(ex, "Error uploading file: {Message}", ex.Message);

				// Handle exceptions and return appropriate error response
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
			}
		}

		[HttpGet("list/{applicantId}")]
		[ProducesResponseType(typeof(ApiItemResponse<ApplicantDocumentDto>), 200)]
		public async Task<IActionResult> GetListByApplicantId(int applicantId)
		{
			try
			{
				var response = (await _ApplicantDocumentService.GetList())
					.Where(r => r.ApplicantId == applicantId);

				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching applicant document list by applicant ID: {Message}", ex.Message);
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error fetching applicant document list by applicant ID: {ex.Message}");
			}
		}

		[HttpGet("download")]
		public async Task<IActionResult> DownloadFile([FromQuery] string filePath)
		{
			try
			{
				var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
				return File(fileBytes, "application/octet-stream", Path.GetFileName(filePath));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error downloading file: {Message}", ex.Message);
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error downloading file: {ex.Message}");
			}
		}

        //[HttpGet("open/{applicantDocumentId}")]
        //[ProducesResponseType(typeof(ApiItemResponse<FileAttachmentDto>), 200)]
        //public async Task<IActionResult> OpenFile(int applicantDocumentId)
        //{
        //	try
        //	{
        //		// Retrieve file attachment by ID
        //		var response = await _ApplicantDocumentService.GetById(applicantDocumentId);
        //		var applicantAttachment = response.Data;

        //		// Check if the file attachment exists
        //		if (applicantAttachment == null)
        //		{
        //			return NotFound($"applicantAttachment with ID {applicantDocumentId} not found.");
        //		}

        //		// Check if the file path is valid and the file exists
        //		if (string.IsNullOrEmpty(applicantAttachment.FilePath) || !System.IO.File.Exists(applicantAttachment.FilePath))
        //		{
        //			return NotFound($"File not found: {applicantAttachment.FilePath}");
        //		}

        //		// Read the file bytes
        //		var fileBytes = await System.IO.File.ReadAllBytesAsync(applicantAttachment.FilePath);
        //		var contentType = GetContentType(applicantAttachment.FilePath);

        //		// Return the file as a response
        //		return File(fileBytes, contentType, Path.GetFileName(applicantAttachment.FilePath));
        //	}
        //	catch (Exception ex)
        //	{
        //		// Log the error message for debugging purposes
        //		_logger.LogError(ex, "Error opening file: {Message}", ex.Message);
        //		return StatusCode((int)HttpStatusCode.InternalServerError, "Error opening file");
        //	}
        //}

        [HttpGet("open/{applicantDocumentId:int}")]
        public async Task<IActionResult> OpenFile(int applicantDocumentId)
        {
            try
            {
                var response = await _ApplicantDocumentService.GetById(applicantDocumentId);
                var GarageFileAttachment = response.Data;

                if (GarageFileAttachment == null)
                    return NotFound($"File with ID {applicantDocumentId} not found.");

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

        [HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(ApplicantDocumentDto), 200)]
		public async Task<IActionResult> Put([FromBody] ApplicantDocumentDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
                var response = await _ApplicantDocumentService.Create(dto);
                string preparedUserName = User?.Identity?.Name ?? string.Empty;
                var user = await _user.GetByUserName(preparedUserName);
                if (user == null)
                {
                    return BadRequest(new { Message = "User not found." });
                }

                preparedUserName = $"{user.UserName}";
                string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                                   ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                var logRes = await _log.Create(new GlobalOperationLogDto
                {
                    UserName = preparedUserName,
                    IpAddress = ipAddress,
                    Description = $"User Update Applicant Document with this Id {dto.ApplicantId}",
                    Module = (Application.Dtos.VMS.Modules)Modules.LicenseManagment,
                    Status = "Success",
                    TimeAccessed = DateTime.Now,
                    Type = "Applicant Registration in License Managment"
                });
                return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error editing applicant document: {Message}", ex.Message);
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error editing applicant document: {ex.Message}");
			}
		}

		//[HttpDelete("{id}")]
		//[ProducesResponseType(typeof(ResultMessageDto), 201)]
		//public async Task<IActionResult> Delete(int id)
		//{
		//    try
		//    {
		//        var response = await _ApplicantDocumentService.Delete(id);
		//        return Ok(response);
		//    }
		//    catch (Exception ex)
		//    {
		//        _logger.LogError(ex, "Error deleting applicant document: {Message}", ex.Message);
		//        return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting applicant document: {ex.Message}");
		//    }
		//}
		[HttpDelete("{applicantId}")]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Delete(int applicantId)
		{
			try
			{
				var response = await _ApplicantDocumentService.Delete(applicantId);
				return Ok(response);
			}
			catch (Exception)
			{
				throw;
			}
		}
		private string GetContentType(string fileName)
		{
			var provider = new FileExtensionContentTypeProvider();
			if (!provider.TryGetContentType(fileName, out var contentType))
			{
				contentType = "application/octet-stream";
			}
			return contentType;
		}
	}
}

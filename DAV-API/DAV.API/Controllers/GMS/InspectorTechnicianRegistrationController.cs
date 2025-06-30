using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.GMS;
using DAV.Application.Services.GMServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // Add this to use ILogger

using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using Microsoft.AspNetCore.StaticFiles;
namespace DAV.API.Controllers.GMS
{
    [Route("api/InspectorTechnician_Registration")]
    [ApiController]
    public class InspectorTechnicianRegistrationController : BaseController
    {
        private readonly IInspectorTechnicianRegistrationService _inspectorTechnicianRegistrationService;
        private readonly ILogger<InspectorTechnicianRegistrationController> _logger; // Logger for the controller

        public InspectorTechnicianRegistrationController(
            IInspectorTechnicianRegistrationService inspectorTechnicianRegistrationService,
            ILogger<InspectorTechnicianRegistrationController> logger) // Inject ILogger
        {
            SetUserClaims();
            _inspectorTechnicianRegistrationService = inspectorTechnicianRegistrationService;
            _logger = logger; // Initialize the logger
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<InspectorTechnicianRegistrationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _inspectorTechnicianRegistrationService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<InspectorTechnicianRegistrationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _inspectorTechnicianRegistrationService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<InspectorTechnicianRegistrationDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _inspectorTechnicianRegistrationService.GetById(id);
                if (response == null)
                {
                    return NotFound(new ResultMessageDto { Message = "Item not found." });
                }
                return Ok(response);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while fetching item with id {Id}.", id);
                return StatusCode(500, new ResultMessageDto { Message = "Internal server error." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while fetching item with id {Id}.", id);
                return StatusCode(500, new ResultMessageDto { Message = "An unexpected error occurred." });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ResultMessageDto), 400)]
        public async Task<IActionResult> Post([FromBody] InspectorTechnicianRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectorTechnicianRegistrationService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while creating item.");
                return StatusCode(500, new ResultMessageDto { Message = "Internal server error." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while creating item.");
                return StatusCode(500, new ResultMessageDto { Message = "An unexpected error occurred." });
            }
        }


        [HttpPost("File")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(FileAttachmentDto), 200)]
        public async Task<IActionResult> PostPhoto([FromForm] FileAttachmentDto dto)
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
                var uploadsFolder = Path.Combine(rootPath, $"uploads\\GarageInstitute\\TechnicianFile\\{dto.InspectionInstitutionRegistrationId}");

                // Create the uploads folder if it doesn't exist
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Construct the file path
                var filePath = Path.Combine(uploadsFolder, dto.File.FileName);
                filePath = removeRootPath(filePath);

                // Save the uploaded file to the specified path
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }

                // Update the DTO with file details
                var getresponse = await _inspectorTechnicianRegistrationService.GetById(dto.InspectorTechnicianRegistrationId ?? 0);
                InspectorTechnicianRegistrationDto agarageDto = getresponse.Data;
                agarageDto.TechnicianFile = filePath;
                var editresponse = await _inspectorTechnicianRegistrationService.Edit(agarageDto);
                return CreatedAtRoute("", new { id = editresponse.Id }, editresponse);

            }
            catch (Exception ex)
            {
                // Log the exception using ILogger


                // Handle exceptions and return appropriate error response
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
            }
        }

        private string removeRootPath(string path)
        {
            string keyword = "uploads";
            int index = path.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                return path.Substring(index);
            }
            else
            {
                return path; // Keyword not found, return the original path
            }
        }



        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        [ProducesResponseType(typeof(ResultMessageDto), 400)]
        public async Task<IActionResult> Put([FromBody] InspectorTechnicianRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectorTechnicianRegistrationService.Edit(dto);
                return Ok(response);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while updating item.");
                return StatusCode(500, new ResultMessageDto { Message = "Internal server error." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating item.");
                return StatusCode(500, new ResultMessageDto { Message = "An unexpected error occurred." });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        [ProducesResponseType(typeof(ResultMessageDto), 404)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _inspectorTechnicianRegistrationService.Delete(id);
                if (response == null)
                {
                    return NotFound(new ResultMessageDto { Message = "Item not found." });
                }
                return Ok(response);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while deleting item with id {Id}.", id);
                return StatusCode(500, new ResultMessageDto { Message = "Internal server error." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting item with id {Id}.", id);
                return StatusCode(500, new ResultMessageDto { Message = "An unexpected error occurred." });
            }
        }
    }
}

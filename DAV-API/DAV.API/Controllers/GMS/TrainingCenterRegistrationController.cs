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
using Microsoft.IdentityModel.Tokens;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.GMS
{
    [Route("api/Training_center_Registration")]
    [ApiController]
    public class TrainingCenterRegistrationController : BaseController
    {
        private readonly ITrainingCenterRegistrationService _trainingCenterRegistrationService;

        public TrainingCenterRegistrationController(ITrainingCenterRegistrationService trainingCenterRegistrationService)
        {
            SetUserClaims();
            _trainingCenterRegistrationService = trainingCenterRegistrationService;
        }


        [HttpGet("paged-list-by-category")]
        [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterRegistrationDto>), 200)]
        public async Task<IActionResult> GetPagedByCategory([FromQuery] Pageable pageable, string? licencetype, string? phonnumber, string? name)
        {
            var response = await _trainingCenterRegistrationService.GetAll(pageable, licencetype, phonnumber, name);
            return Ok(response);
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterRegistrationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _trainingCenterRegistrationService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<TrainingCenterRegistrationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _trainingCenterRegistrationService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterRegistrationDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _trainingCenterRegistrationService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TrainingCenterRegistrationDto), 200)]
        public async Task<IActionResult> Post([FromBody] TrainingCenterRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _trainingCenterRegistrationService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TrainingCenterRegistrationDto), 200)]
        public async Task<IActionResult> Put([FromBody] TrainingCenterRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _trainingCenterRegistrationService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("File")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TrainingCenterFileAttachmentDto), 200)]
        public async Task<IActionResult> PostPhoto([FromForm] TrainingCenterFileAttachmentDto dto)
        {
            // Check if dto is null
            if (dto == null)
            {
                return BadRequest("DTO is null. Please provide valid data.");
            }

            // Check if file is null or empty
            if (dto.File == null || dto.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // Validate model state
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Ensure TrainingCenterRegistrationId is valid
            if (dto.TrainingCenterRegistrationId <= 0)
            {
                return BadRequest("Invalid TrainingCenterRegistrationId.");
            }

            try
            {
                var rootPath = Directory.GetCurrentDirectory();
                var uploadsFolder = Path.Combine(rootPath, $"uploads\\Tcr\\{dto.TrainingCenterRegistrationId}");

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

                // Fetch the training center registration data
                var getresponse = await _trainingCenterRegistrationService.GetById(dto.TrainingCenterRegistrationId);

                // Check if getresponse or getresponse.Data is null
                if (getresponse == null || getresponse.Data == null)
                {
                    return NotFound("Training center registration not found.");
                }

                // Update the DTO with file details
                TrainingCenterRegistrationDto agarageDto = getresponse.Data;
                agarageDto.TCFile = filePath;

                // Save the updated DTO
                var editresponse = await _trainingCenterRegistrationService.Edit(agarageDto);

                // Check if editresponse is null
                if (editresponse == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Failed to update training center registration.");
                }

                return CreatedAtRoute("", new { id = editresponse.Id }, editresponse);
            }
            catch (Exception ex)
            {
                // Log the exception using ILogger
               // _logger.LogError(ex, "Error uploading file.");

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

        private string GetContentType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _trainingCenterRegistrationService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

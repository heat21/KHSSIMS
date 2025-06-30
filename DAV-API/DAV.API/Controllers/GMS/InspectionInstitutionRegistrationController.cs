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
using DAV.Application.Dtos.VMS.VMSSetting;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.GMS
{
    [Route("api/InspectionInstitution_Registration")]
    [ApiController]
    public class InspectionInstitutionRegistrationController : BaseController
    {
        private readonly IInspectionInstitutionRegistrationService _inspectionInstitutionRegistrationService;

        public InspectionInstitutionRegistrationController(IInspectionInstitutionRegistrationService inspectionInstitutionRegistrationService)
        {
            SetUserClaims();
            _inspectionInstitutionRegistrationService = inspectionInstitutionRegistrationService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<InspectionInstitutionRegistrationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _inspectionInstitutionRegistrationService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<InspectionInstitutionRegistrationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _inspectionInstitutionRegistrationService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<InspectionInstitutionRegistrationDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _inspectionInstitutionRegistrationService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpGet("paged-list-by-category")]
        [ProducesResponseType(typeof(ApiItemResponse<InspectionInstitutionRegistrationDto>), 200)]
        public async Task<IActionResult> GetPagedByCategory([FromQuery] Pageable pageable, string? garagetype, string? phonnumber,string? name)
        {
            var response = await _inspectionInstitutionRegistrationService.GetAll(pageable, garagetype, phonnumber, name);
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectionInstitutionRegistrationDto), 200)]
        public async Task<IActionResult> Post([FromBody] InspectionInstitutionRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectionInstitutionRegistrationService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(InspectionInstitutionRegistrationDto), 200)]
        public async Task<IActionResult> Put([FromBody] InspectionInstitutionRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _inspectionInstitutionRegistrationService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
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
                var uploadsFolder = Path.Combine(rootPath, $"uploads\\GarageInstitute\\{dto.InspectionInstitutionRegistrationId}");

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
                var getresponse = await _inspectionInstitutionRegistrationService.GetById(dto.InspectionInstitutionRegistrationId??0);
                InspectionInstitutionRegistrationDto agarageDto = getresponse.Data;
                agarageDto.GarageFile = filePath;
                var editresponse = await _inspectionInstitutionRegistrationService.Edit(agarageDto);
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
                var response = await _inspectionInstitutionRegistrationService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

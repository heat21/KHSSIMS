
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common.Pagination;
namespace DAV.API.Controllers.SIMS
{
    [Tags(" Student Bio")]
    [Route("api/student-bio")]
    [ApiController]
    public class StudentBioController : BaseController
    {

        private readonly IStudentBioService _StudentBioService;
        public StudentBioController(IStudentBioService StudentBioService)
        {
            SetUserClaims();
            _StudentBioService = StudentBioService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<StudentBioDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _StudentBioService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<StudentBioDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _StudentBioService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<StudentBioDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _StudentBioService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list-by-id/{id}")]
        [ProducesResponseType(typeof(List<StudentBioDto>), 200)]
        public async Task<IActionResult> GetListById(int id)
        {
            try
            {
                var response = await _StudentBioService.GetListById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentBioDto), 200)]
        public async Task<IActionResult> Post([FromBody] StudentBioDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentBioService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentBioDto), 200)]
        public async Task<IActionResult> Put([FromBody] StudentBioDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentBioService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _StudentBioService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("photo")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentBioPhotoDto), 200)]
        public async Task<IActionResult> PostPhoto([FromForm] StudentBioPhotoDto dto)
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
                var uploadsFolder = Path.Combine(rootPath, $"uploads/studentphoto/{dto.StudentBioId}");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                dto.FileName = dto.File.FileName;
                dto.FileSize = dto.File.Length;

                var filePath = Path.Combine(uploadsFolder, dto.FileName);
                filePath = RemoveRootPath(filePath);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }

                var getResponse = await _StudentBioService.GetById(dto.StudentBioId);
                if (getResponse == null || getResponse.Data == null)
                {
                    return NotFound("Student not found.");
                }

                var licenseDto = getResponse.Data;
                licenseDto.Photo = filePath;

                var editResponse = await _StudentBioService.Edit(licenseDto);
                if (editResponse == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Error updating license.");
                }

                return CreatedAtRoute("", new { id = editResponse.Id }, editResponse);
            }
            catch (Exception ex)
            {
               // _logger.LogError(ex, "Error uploading file: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error uploading file: {ex.Message}");
            }
        }
        private string RemoveRootPath(string path)
        {
            string keyword = "uploads";
            int index = path.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

            if (index != -1)
            {
                return path.Substring(index);
            }
            else
            {
                return path;
            }
        }
    }

    public class StudentBioPhotoDto
    {
        public int StudentBioId { get; set; }
        public IFormFile? File { get; set; }
        public string? FileName { get; set; }
        public long FileSize { get; set; }


    }

}
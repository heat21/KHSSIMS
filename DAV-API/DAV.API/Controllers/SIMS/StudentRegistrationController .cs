using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.StudentRegistration;

namespace DAV.API.Controllers.SIMS
{
    [Tags("Student Registration")]
    [Route("api/student-registration")]
    [ApiController]
    public class StudentRegistrationController : BaseController
    {

        private readonly IStudentRegistrationService _StudentRegistrationService;
        public StudentRegistrationController(IStudentRegistrationService StudentRegistrationService)
        {
            SetUserClaims();
            _StudentRegistrationService = StudentRegistrationService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<StudentRegistrationDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _StudentRegistrationService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<StudentRegistrationDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _StudentRegistrationService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<StudentRegistrationDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _StudentRegistrationService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentRegistrationDto), 200)]
        public async Task<IActionResult> Post([FromBody] StudentRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentRegistrationService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentRegistrationDto), 200)]
        public async Task<IActionResult> Put([FromBody] StudentRegistrationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentRegistrationService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("student/{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<StudentRegistrationDto>), 200)]
        public async Task<IActionResult> GetStudentForRegistration(int id)
        {
            try
            {
                var response = await _StudentRegistrationService.GetStudentForRegistration(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                   // Success = false,
                    Message = $"Error retrieving student: {ex.Message}"
                });
            }
        }
        [HttpDelete]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _StudentRegistrationService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }

}
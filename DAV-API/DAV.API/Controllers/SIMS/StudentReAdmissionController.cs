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
    [Route("api/student-ReAdmission")]
    [ApiController]
    public class StudentReAdmissionController : BaseController
    {

        private readonly IStudentReAdmissionService _StudentReAdmissionService;
        public StudentReAdmissionController(IStudentReAdmissionService StudentReAdmissionService)
        {
            SetUserClaims();
            _StudentReAdmissionService = StudentReAdmissionService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<StudentReAdmissionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _StudentReAdmissionService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<StudentReAdmissionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _StudentReAdmissionService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<StudentReAdmissionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _StudentReAdmissionService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentReAdmissionDto), 200)]
        public async Task<IActionResult> Post([FromBody] StudentReAdmissionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentReAdmissionService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentReAdmissionDto), 200)]
        public async Task<IActionResult> Put([FromBody] StudentReAdmissionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentReAdmissionService.Edit(dto);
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
                var response = await _StudentReAdmissionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }
}


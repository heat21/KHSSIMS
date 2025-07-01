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
    [Route("api/student-withdrawal")]
    [ApiController]
    public class StudentWithDrawalController : BaseController
    {

        private readonly IStudentWithDrawalService _StudentWithDrawalService;
        public StudentWithDrawalController(IStudentWithDrawalService StudentWithDrawalService)
        {
            SetUserClaims();
            _StudentWithDrawalService = StudentWithDrawalService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<StudentWithDrawalDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _StudentWithDrawalService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<StudentWithDrawalDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _StudentWithDrawalService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<StudentWithDrawalDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _StudentWithDrawalService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentWithDrawalDto), 200)]
        public async Task<IActionResult> Post([FromBody] StudentWithDrawalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentWithDrawalService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentWithDrawalDto), 200)]
        public async Task<IActionResult> Put([FromBody] StudentWithDrawalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentWithDrawalService.Edit(dto);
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
                var response = await _StudentWithDrawalService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }

}


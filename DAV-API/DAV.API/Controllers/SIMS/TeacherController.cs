
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
namespace DAV.API.Controllers.SIMS
{
    [Tags(" Teacher ")]
    [Route("api/teacher")]
    [ApiController]
    public class TeacherController : BaseController
    {

        private readonly ITeacherService _TeacherService;
        public TeacherController(ITeacherService TeacherService)
        {
            SetUserClaims();
            _TeacherService = TeacherService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<TeacherDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _TeacherService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<TeacherDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _TeacherService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<TeacherDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _TeacherService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TeacherDto), 200)]
        public async Task<IActionResult> Post([FromBody] TeacherDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _TeacherService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TeacherDto), 200)]
        public async Task<IActionResult> Put([FromBody] TeacherDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _TeacherService.Edit(dto);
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
                var response = await _TeacherService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }




    }
}
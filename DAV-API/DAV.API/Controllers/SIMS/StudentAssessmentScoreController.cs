
using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Domain.Common;
using DAV.Application.Services;
namespace DAV.API.Controllers.SIMS
{
    [Tags(" Student Assessment Score")]
    [Route("api/student-assessment-score")]
    [ApiController]
    public class StudentAssessmentScoreController : BaseController
    {

        private readonly IStudentAssessmentScoreService _StudentAssessmentScoreService;
        private readonly IRegistrationService _registrationService;
        public StudentAssessmentScoreController(IStudentAssessmentScoreService StudentAssessmentScoreService, IRegistrationService RegistrationService)
        {
            SetUserClaims();
            _StudentAssessmentScoreService = StudentAssessmentScoreService;
            _registrationService = RegistrationService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<StudentAssessmentScoreDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _StudentAssessmentScoreService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<StudentAssessmentScoreDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _StudentAssessmentScoreService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<StudentAssessmentScoreDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _StudentAssessmentScoreService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        //[HttpGet("students")]
        //[ProducesResponseType(typeof(List<StudentScoreDto>), 200)]
        //public async Task<IActionResult> GetStudentsByAssessment([FromQuery] int assessmentId, [FromQuery] GradeLevel gradeLevel)
        //{
        //    var students = await _registrationService.GetStudentsByAssessmentAsync(assessmentId, gradeLevel);
        //    return Ok(students);
        //}

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentAssessmentScoreDto), 200)]
        public async Task<IActionResult> Post([FromBody] StudentAssessmentScoreDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentAssessmentScoreService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(StudentAssessmentScoreDto), 200)]
        public async Task<IActionResult> Put([FromBody] StudentAssessmentScoreDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _StudentAssessmentScoreService.Edit(dto);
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
                var response = await _StudentAssessmentScoreService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpGet("students")]
        public async Task<IActionResult> GetStudentsForAssessment([FromQuery] int assessmentId)
        {
            var students = await _StudentAssessmentScoreService.GetStudentsForAssessmentAsync(assessmentId);
            return Ok(students);
        }


    }
}
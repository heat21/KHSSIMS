using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Common.ApiResponse;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Services.SIMS.StudentBio;

namespace DAV.API.Controllers.SIMS
{
    [Tags("Assessment Score")]
    [Route("api/assessment-score")]
    [ApiController]
    public class AssessmentScoreController : ControllerBase
    {
        private readonly IStudentAssessmentScoreService _studentAssessmentScoreService;

        public AssessmentScoreController(IStudentAssessmentScoreService studentAssessmentScoreService)
        {
            _studentAssessmentScoreService = studentAssessmentScoreService;
        }

        // ✅ GET: api/assessment-score/students?assessmentId=5
        [HttpGet("students")]
        [ProducesResponseType(typeof(List<StudentScoreDto>), 200)]
        public async Task<IActionResult> GetStudentsForAssessment([FromQuery] int assessmentId)
        {
            var result = await _studentAssessmentScoreService.GetStudentsForAssessmentAsync(assessmentId);
            return Ok(result);
        }

        // ✅ POST: api/assessment-score/save
        [HttpPost("save")]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        public async Task<IActionResult> SaveScores([FromBody] List<StudentAssessmentScoreDto> scores)
        {
            var result = await _studentAssessmentScoreService.SaveStudentScoresAsync(scores);
            return Ok(result);
        }
    }
}

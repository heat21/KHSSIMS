using Microsoft.AspNetCore.Mvc;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ExaminationService; // Corrected namespace

namespace DAV.API.Controllers.LMSController
{
    [Route("api/submit-answer")]
    [ApiController]
    public class ExamAnswersController : ControllerBase
    {
        private readonly IQuestionService _questionService; // Ensure this service is injected

        public ExamAnswersController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        // POST api/submit-answer/submit
        [HttpPost("submit")]
        public async Task<ActionResult<int>> SubmitAnswer([FromBody] List<ExamAnswerDto> answeredQuestions)
        {
            var questions = await _questionService.GetList();
            int score = 0;

            foreach (var answeredQuestion in answeredQuestions)
            {
                var originalQuestion = questions.FirstOrDefault(q => q.QuestionId == answeredQuestion.ExamDetailId);
                if (originalQuestion != null && originalQuestion.Answer == answeredQuestion.UserAnswer)
                {
                    score++;
                }
            }

            return Ok(score);
        }
    }
}

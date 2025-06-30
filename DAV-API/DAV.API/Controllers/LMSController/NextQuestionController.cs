using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ExaminationService; // Ensure this namespace matches your project

namespace DAV.API.Controllers.LMSController
{
    [Route("api/next-question")]
    [ApiController]
    public class NextQuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public NextQuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        // POST api/next/next
        [HttpPost("next")]
        public async Task<ActionResult<string>> GetNextButtonText([FromBody] List<NextQuestionDto> answeredQuestions)
        {
            var questions = await _questionService.GetList();
            int currentQuestionIndex = 0; // Replace with actual current question index
            int totalQuestions = questions.Count; // Replace with actual total number of questions

            bool isFirst = IsFirstQuestion(currentQuestionIndex);
            bool isLast = IsLastQuestion(currentQuestionIndex, totalQuestions);
            string nextButtonText = GetNextButtonText(currentQuestionIndex, totalQuestions);

            return Ok(nextButtonText);
        }

        private bool IsFirstQuestion(int currentQuestionIndex)
        {
            return currentQuestionIndex == 0;
        }

        private bool IsLastQuestion(int currentQuestionIndex, int totalQuestions)
        {
            return currentQuestionIndex == totalQuestions - 1;
        }

        private string GetNextButtonText(int currentQuestionIndex, int totalQuestions)
        {
            return IsLastQuestion(currentQuestionIndex, totalQuestions) ? "Submit" : "Next";
        }
    }
}

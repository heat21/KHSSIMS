using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/exam-question")]
    [ApiController]
    public class ExamQuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        private readonly IExamDetailService _examDetailService;

        public ExamQuestionController(IQuestionService questionService, IExamDetailService examDetailService)
        {
            _questionService = questionService;
            _examDetailService = examDetailService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(List<ExamQuestionDto>), 200)]
        
        public async Task<IActionResult> GetAll(int id)
        {
            //var questions = await _questionService.GetList();
            var examQuestions = await _examDetailService.GetListByExamId(id);
            List<ExamQuestionDto> list=new List<ExamQuestionDto>();

            foreach(var examQuestion in examQuestions)
            {
                var question= await _questionService.GetById(examQuestion.QuestionId);
                var q= question.Data;
                var questionDto = new ExamQuestionDto
                {
                    ExamDetailId = examQuestion.ExamDetailId,
                    QuestionId = examQuestion.QuestionId,
                    TextQuestion = q.TextQuestion,
                    QuestionImge = q.QuestionImge,
                    UserAnswer= examQuestion.UserAnswer!=null? (int)examQuestion.UserAnswer:0,
                    Choices =
                [
                    new ExamQuestionChoiceDto { ChoiceId = 1, IsChoice1Image=q.IsChoice1Image, Choice1Text = q.Choice1Text, Choice1Image = q.Choice1Image },
                    new ExamQuestionChoiceDto { ChoiceId = 2, IsChoice2Image=q.IsChoice2Image,Choice2Text = q.Choice2Text, Choice2Image = q.Choice2Image },
                    new ExamQuestionChoiceDto { ChoiceId = 3, IsChoice3Image=q.IsChoice3Image,Choice3Text = q.Choice3Text, Choice3Image = q.Choice3Image },
                    new ExamQuestionChoiceDto { ChoiceId = 4, IsChoice4Image=q.IsChoice4Image,Choice4Text = q.Choice4Text, Choice4Image = q.Choice4Image },
                    new ExamQuestionChoiceDto { ChoiceId = 5, IsChoice5Image=q.IsChoice5Image,Choice5Text = q.Choice5Text, Choice5Image = q.Choice5Image }
                ]
                };

                list.Add(questionDto);
            }

            

            return Ok(list);
        }

    }
}
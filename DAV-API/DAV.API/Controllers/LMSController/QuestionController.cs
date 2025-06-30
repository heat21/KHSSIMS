using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using QuestPDF.Fluent;
using System.IO;
using DAV.Domain.Models.LMS.Examination;
using QuestPDF.Infrastructure;
using QuestPDF.Drawing;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/Question")]
    [ApiController]
    public class QuestionController : BaseController
    {
        private readonly IQuestionService _QuestionService;

        public QuestionController(IQuestionService QuestionService)
        {
            SetUserClaims();
            _QuestionService = QuestionService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<QuestionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _QuestionService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<QuestionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _QuestionService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<QuestionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _QuestionService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(QuestionDto), 200)]
        public async Task<IActionResult> Post([FromBody] QuestionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _QuestionService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(QuestionDto), 200)]
        public async Task<IActionResult> Put([FromBody] QuestionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _QuestionService.Edit(dto);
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
                var response = await _QuestionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        // New Endpoint for Generating PDF Report
        [HttpGet("GenerateQuestionReport")]
        public IActionResult GenerateQuestionReport()
        {
            try
            {
                // Simulating a question without an image
                var questionText = "Sample Question Text";

                // Generate the PDF document
                var document = new QuestionReportDocument(questionText);
                using var pdfStream = new MemoryStream();
                document.GeneratePdf(pdfStream);

                // Return the PDF file
                pdfStream.Position = 0;
                return File(pdfStream.ToArray(), "application/pdf", "QuestionReport.pdf");
            }
            catch (Exception ex)
            {
                // Log error details here if necessary
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }

    // QuestPDF Document Implementation
    public class QuestionReportDocument : IDocument
    {
        private readonly string _questionText;

        public QuestionReportDocument(string questionText)
        {
            _questionText = questionText;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Content().PaddingVertical(10).Column(column =>
                {
                    column.Item().Text(_questionText).FontSize(16);
                });
            });
        }
    }
}
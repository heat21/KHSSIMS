using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/Question-Category")]
    [ApiController]
    public class QuestionCategoryController : BaseController
    {
        private readonly IQuestionCategoryService _QuestionCategoryService;
        public QuestionCategoryController(IQuestionCategoryService QuestionCategoryService)
        {
            SetUserClaims();
            _QuestionCategoryService = QuestionCategoryService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<QuestionCategoryDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _QuestionCategoryService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<QuestionCategoryDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _QuestionCategoryService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<QuestionCategoryDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _QuestionCategoryService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(QuestionCategoryDto), 200)]
        public async Task<IActionResult> Post([FromBody] QuestionCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _QuestionCategoryService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(QuestionCategoryDto), 200)]
        public async Task<IActionResult> Put([FromBody] QuestionCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _QuestionCategoryService.Edit(dto);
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
                var response = await _QuestionCategoryService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
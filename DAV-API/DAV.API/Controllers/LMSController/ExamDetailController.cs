using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/Exam-Detail")]
    [ApiController]
    public class ExamDetailController : BaseController
    {
        private readonly IExamDetailService _ExamDetailService;
        public ExamDetailController(IExamDetailService ExamDetailService)
        {
            SetUserClaims();
            _ExamDetailService = ExamDetailService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ExamDetailDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _ExamDetailService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ExamDetailDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _ExamDetailService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ExamDetailDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _ExamDetailService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamDetailDto), 200)]
        public async Task<IActionResult> Post([FromBody] ExamDetailDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _ExamDetailService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw ;
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ExamDetailDto), 200)]
        public async Task<IActionResult> Put([FromBody] ExamDetailDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _ExamDetailService.Edit(dto);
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
                var response = await _ExamDetailService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
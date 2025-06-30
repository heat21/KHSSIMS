using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Dtos.LMS;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
namespace DAV.API.Controllers.LMSController
{
    [Route("api/training-center")]
    [ApiController]
    public class TrainingCenterController : BaseController
    {
        private readonly ITrainingCenterService _TrainingCenterService;
        public TrainingCenterController(ITrainingCenterService TrainingCenterService)
        {
            SetUserClaims();
            _TrainingCenterService = TrainingCenterService;
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _TrainingCenterService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<TrainingCenterDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _TrainingCenterService.GetList();
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<TrainingCenterDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _TrainingCenterService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TrainingCenterDto), 200)]
        public async Task<IActionResult> Post([FromBody] TrainingCenterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _TrainingCenterService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(TrainingCenterDto), 200)]
        public async Task<IActionResult> Put([FromBody] TrainingCenterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _TrainingCenterService.Edit(dto);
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
                var response = await _TrainingCenterService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
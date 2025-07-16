using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.Settings;
using DAV.Application.Dtos.Settings;
using AutoMapper;

namespace DAV.API.Controllers.Settings
{
    [Tags("Assessment Type")]
    [Route("api/assessment-type")]
    [ApiController]
    public class AssessmentTypeController : BaseController
    {
        private readonly IAssessmentTypeService _AssessmentTypeService;
        private readonly IMapper _mapper;

        public AssessmentTypeController(
            IAssessmentTypeService assessmentTypeService,
            IMapper mapper)
        {
            _AssessmentTypeService = assessmentTypeService;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<AssessmentTypeDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _AssessmentTypeService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<AssessmentTypeDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _AssessmentTypeService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<AssessmentTypeDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _AssessmentTypeService.GetById(id);
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(AssessmentTypeDto), 201)]
        public async Task<IActionResult> Post([FromBody] AssessmentTypeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _AssessmentTypeService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(AssessmentTypeDto), 200)]
        public async Task<IActionResult> Put([FromBody] AssessmentTypeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _AssessmentTypeService.Edit(dto);
            return Ok(response);
        }

        [HttpDelete]
        [ProducesResponseType(200)]
        public async Task<IActionResult> Delete(int id)
        {
            await _AssessmentTypeService.Delete(id);
            return Ok();
        }
    }
}
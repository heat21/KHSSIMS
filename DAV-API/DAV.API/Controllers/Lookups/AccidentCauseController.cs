using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Services.LookupServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.Lookups
{
    [Route("api/accident-causes")]
    [ApiController]
    public class AccidentCauseController : BaseController
    {
        private readonly IAccidentCauseService _accidentCauseService;

        public AccidentCauseController(IAccidentCauseService accidentCauseService)
        {
            SetUserClaims();
            _accidentCauseService = accidentCauseService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<AccidentCauseDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _accidentCauseService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<AccidentCauseDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _accidentCauseService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<AccidentCauseDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _accidentCauseService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AccidentCauseDto), 200)]
        public async Task<IActionResult> Post([FromBody] AccidentCauseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _accidentCauseService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AccidentCauseDto), 200)]
        public async Task<IActionResult> Put([FromBody] AccidentCauseDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _accidentCauseService.Edit(dto);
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
                var response = await _accidentCauseService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

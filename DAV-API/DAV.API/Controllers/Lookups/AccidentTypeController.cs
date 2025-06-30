using DAV.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Services.LookupServices;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;

namespace DAV.API.Controllers.Lookups
{
    [Route("api/accident-type")]
    [ApiController]
    public class AccidentTypeController : BaseController
    {
        private readonly IAccidentTypeService _accidentTypeService;

        public AccidentTypeController(IAccidentTypeService accidentTypeService)
        {
            SetUserClaims();
            _accidentTypeService = accidentTypeService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<AccidentTypeDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _accidentTypeService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<AccidentTypeDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _accidentTypeService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<AccidentTypeDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _accidentTypeService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AccidentTypeDto), 200)]
        public async Task<IActionResult> Post([FromBody] AccidentTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _accidentTypeService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                //throw new Exception(ex.Message);
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(AccidentTypeDto), 200)]
        public async Task<IActionResult> Put([FromBody] AccidentTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _accidentTypeService.Edit(dto);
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
                var response = await _accidentTypeService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DAV.API.Controllers.VMS
{
    [Route("api/PlateNumber-Return")]
    [ApiController]
    public class PlateNumberReturnController : BaseController
    {
        private readonly IPlateNumberReturnService _PlateNumberReturnService;

        public PlateNumberReturnController(IPlateNumberReturnService PlateNumberReturnService)
        {
            SetUserClaims();
            _PlateNumberReturnService = PlateNumberReturnService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<PlateNumberReturnDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _PlateNumberReturnService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<PlateNumberReturnDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _PlateNumberReturnService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<PlateNumberReturnDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _PlateNumberReturnService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(PlateNumberReturnDto), 200)]
        public async Task<IActionResult> Post([FromBody] PlateNumberReturnDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _PlateNumberReturnService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(PlateNumberReturnDto), 200)]
        public async Task<IActionResult> Put([FromBody] PlateNumberReturnDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _PlateNumberReturnService.Edit(dto);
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
                var response = await _PlateNumberReturnService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

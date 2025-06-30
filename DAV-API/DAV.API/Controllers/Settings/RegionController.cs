using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.Settings;


namespace DAV.API.Controllers.Settings
{
    [Route("api/Region")]
    [ApiController]
    public class RegionController : BaseController
    {
        private readonly IRegionService _regionService;

        public RegionController(IRegionService regionService)
        {
            SetUserClaims();
            _regionService = regionService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<RegionDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _regionService.GetAll(pageable);
            return Ok(response);  
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<RegionDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _regionService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<RegionDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _regionService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list/{countryId}")]
        [ProducesResponseType(typeof(ApiItemResponse<RegionDto>), 200)]
        public async Task<IActionResult> GetByCountryId(int countryId)
        {
            try
            {
                var response = (await _regionService.GetList())
                    .Where(r => r.CountryId == countryId);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(RegionDto), 200)]
        public async Task<IActionResult> Post([FromBody] RegionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _regionService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(RegionDto), 200)]
        public async Task<IActionResult> Put([FromBody] RegionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _regionService.Edit(dto);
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
                var response = await _regionService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

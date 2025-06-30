using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Application.Services.VMSServices.VMSSettingServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.VMS.VMSSetting
{
    [Route("api/Thirdpart-catagory")]
    [ApiController]
    public class ThirdPartyCategoryController : BaseController
    {
        private readonly IThirdPartyCategoryService _thirdPartyCategoryService;

        public ThirdPartyCategoryController(IThirdPartyCategoryService thirdPartyCategoryService)
        {
            SetUserClaims();
            _thirdPartyCategoryService = thirdPartyCategoryService;
        }



        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<ThirdPartyCategoryDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _thirdPartyCategoryService.GetAll(pageable);
            return Ok(response);
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(List<ThirdPartyCategoryDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _thirdPartyCategoryService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<ThirdPartyCategoryDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _thirdPartyCategoryService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ThirdPartyCategoryDto), 200)]
        public async Task<IActionResult> Post([FromBody] ThirdPartyCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _thirdPartyCategoryService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(ThirdPartyCategoryDto), 200)]
        public async Task<IActionResult> Put([FromBody] ThirdPartyCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _thirdPartyCategoryService.Edit(dto);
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
                var response = await _thirdPartyCategoryService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

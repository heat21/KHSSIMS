using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.Settings;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DAV.API.Controllers.Settings
{
    [Tags("Payment Order Type")]
    [Route("api/payment-order-type")]
    [ApiController]
    public class PaymentOrderTypeController : BaseController
    {
        private readonly IPaymentOrderTypeService _PaymentOrderTypeService;

        public PaymentOrderTypeController(IPaymentOrderTypeService PaymentOrderTypeService)
        {
            SetUserClaims();
            _PaymentOrderTypeService = PaymentOrderTypeService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<PaymentOrderTypeDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _PaymentOrderTypeService.GetList();
            return Ok(response);
        }

        [HttpGet("paged-list")]
        [ProducesResponseType(typeof(ApiItemResponse<PaymentOrderTypeDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable, string? code, string? description, int paymentCategory = -1)
        {
            var response = await _PaymentOrderTypeService.GetAll(pageable, code, description, paymentCategory);
            return Ok(response);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiItemResponse<PaymentOrderTypeDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _PaymentOrderTypeService.GetById(id);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(PaymentOrderTypeDto), 200)]
        public async Task<IActionResult> Post([FromBody] PaymentOrderTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _PaymentOrderTypeService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        [ProducesResponseType(typeof(PaymentOrderTypeDto), 200)]
        public async Task<IActionResult> Put([FromBody] PaymentOrderTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _PaymentOrderTypeService.Edit(dto);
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
                var response = await _PaymentOrderTypeService.Delete(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

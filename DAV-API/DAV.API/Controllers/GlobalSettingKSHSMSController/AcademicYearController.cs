using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Domain.Common.Pagination;
using DAV.Application.Services.GlobalKSHSMSSettingService;
using DAV.Application.Services.Settings;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.AuthServices;
using DAV.Domain.Models.VMS;
using AutoMapper;
//using DAV.Domain.Models.VMS.Modules;
using System;
using System.Linq;
using System.Threading.Tasks;
using DAV.Application.Dtos.VMS;
using DAV.Application.Services.VMSServices;

namespace DAV.API.Controllers.Settings
{
    [Route("api/Academic")]
    [ApiController]
    public class AcademicYearController : BaseController
    {
        private readonly IAcademicYearKSHSMSService _academicService;
        private readonly IGlobalOperationLogService _log;
        private readonly IUserService _user;
        private readonly IMapper _mapper;

        public AcademicYearController(
            IAcademicYearKSHSMSService academicService,
            IMapper mapper,
            IUserService user,
            IGlobalOperationLogService globalOperationLogService)
        {
            SetUserClaims();
            _academicService = academicService;
            _log = globalOperationLogService;
            _user = user;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<FiscalYearDto>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            var response = await _academicService.GetAll(pageable);
            return Ok(response);
        }

        [HttpGet("list")]
        [ProducesResponseType(typeof(List<FiscalYearDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _academicService.GetList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiDetailResponse<FiscalYearDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _academicService.GetById(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Post([FromBody] FiscalYearDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _academicService.Create(dto);

                // Log operation
               // await LogOperation($"Created academic year: {dto.Name}", Modules.Setting, "Academic Year Creation");

                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        public async Task<IActionResult> Put([FromBody] FiscalYearDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _academicService.Edit(dto);

                // Log operation
                //await LogOperation($"Updated academic year: {dto.Name}", Modules.Setting, "Academic Year Update");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _academicService.Delete(id);

                // Log operation
               // await LogOperation($"Deleted academic year ID: {id}", Modules.Setting, "Academic Year Deletion");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost("update-status")]
        [ProducesResponseType(typeof(ResultMessageDto), 200)]
        public async Task<IActionResult> UpdateStatus()
        {
            try
            {
                await _academicService.UpdateFiscalYearStatusAsync();

                // Log operation
                //await LogOperation("Updated academic year statuses", Modules.Setting, "Academic Year Status Update");

                return Ok(new ResultMessageDto { Message = "Academic year statuses updated successfully" });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<FiscalYearDto>), 200)]
        public async Task<IActionResult> GetAllFiscalYears()
        {
            try
            {
                var response = await _academicService.GetAllFiscalYearsAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        //private async Task LogOperation(string description, Modules module, string type)
        //{
        //    try
        //    {
        //        string preparedUserName = User?.Identity?.Name ?? string.Empty;
        //        var user = await _user.GetByUserName(preparedUserName);
        //        preparedUserName = $"{user.UserName}";

        //        string ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
        //                          ?? HttpContext.Connection.RemoteIpAddress?.ToString();

        //        await _log.Create(new GlobalOperationLogDto
        //        {
        //            UserName = preparedUserName,
        //            IpAddress = ipAddress,
        //            Description = description,
        //            Module = _mapper.Map<Application.Dtos.VMS.Modules>(module),
        //            Status = "Success",
        //            TimeAccessed = DateTime.Now,
        //            Type = type
        //        });
        //    }
        //    catch
        //    {
        //        // Logging should not break the main operation
        //    }
        //}

        private IActionResult HandleException(Exception ex)
        {
            // Custom exception handling logic
            return StatusCode(500, new ResultMessageDto
            {
                Message = "An error occurred while processing your request",
               // Error = ex.Message
            });
        }
    }
}
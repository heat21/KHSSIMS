using DAV.Application.Dtos.LMS.ReportDtos;
using DAV.Application.Services.VMSServices;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Application.Services.Settings;
using DAV.Domain.Models.LMS.ApplicantRegistration;

namespace DAV.API.Controllers.VehicleReport
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleReportController : ControllerBase
    {
        private readonly IVehicleRegistrationService _vehicleRegistrationService;
        private readonly IMajorService _majorService;
        private readonly IPlateNumberIssuanceService _plateNumberIssuanceService;
        private readonly IVehicleOwnershipCertificateService _vehicleOwnershipCertificateService;
        private readonly IUserService _userService;
        private readonly IRegionService _regionService;

        public VehicleReportController(
            IVehicleRegistrationService vehicleRegistrationService,
            IMajorService majorService,
            IPlateNumberIssuanceService plateNumberIssuanceService,
            IVehicleOwnershipCertificateService vehicleOwnershipCertificateService,
            IUserService userService,
            IRegionService regionService)
        {
            _vehicleRegistrationService = vehicleRegistrationService;
            _majorService = majorService;
            _plateNumberIssuanceService = plateNumberIssuanceService;
            _vehicleOwnershipCertificateService = vehicleOwnershipCertificateService;
            _userService = userService;
            _regionService = regionService;
        }

        [HttpPost("one-vehicle-report")]
        [ProducesResponseType(typeof(List<OneVehicleReportDto>), 200)]
        public async Task<IActionResult> Post([FromBody] OneVehicleParamDto dto)
        {
            // Initialize the list to store the final report
            var reportList = new List<OneVehicleReportDto>();

            // Retrieve necessary data based on Vehicle Registration ID
            var vehicleRegistration = await _vehicleRegistrationService.GetByVehicleRegistrationIdAsync(dto.VehicleRegistrationId);
            if (vehicleRegistration == null)
            {
                return NotFound("Vehicle registration not found.");
            }
            //var region = await _regionService.GetById(vehicleRegistration.RegionId);
            // Populate the report list with data from VehicleRegistration
            var reportEntry = new OneVehicleReportDto
            {
                //Region = vehicleRegistration.RegionId,
                //ChasisNumber = vehicleRegistration.ChasisNumber,

                //Code = vehicleRegistration.Code,
                //MotorNumber = vehicleRegistration.MotorNumber,
                //PlateNumber = vehicleRegistration.PlateNumber,
                //LibrayNumber = vehicleRegistration.LibrayNumber,
                //ModelNumber = vehicleRegistration.ModelNumber
            };

            reportList.Add(reportEntry);

            return Ok(reportList);
        }
    }
}

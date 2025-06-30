using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.LMSSrvices;
using DAV.Domain.Models.LMS.Examination;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Application.Services.Settings;
using Autofac.Builder;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Application.Services.AuthServices;
using DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/owner-report")]
    [ApiController]
    public class EstimationvehicleRepController : ControllerBase
    {
        private readonly IOwnerService _ownerService;

        private readonly ICountryService _countryService;
        private readonly IRegionService _regionService;
        private readonly IZoneService _zoneService;
        private readonly IWeredaService _weredaService;

        private readonly IUserService _userService;

        public EstimationvehicleRepController(
            IOwnerService ownerService,
            ICountryService countryService,
            IRegionService regionService,
            IZoneService zoneService,
            IWeredaService weredaService,

            IUserService userService
            )
        {
            _ownerService = ownerService;
            _countryService = countryService;
            _regionService = regionService;
            _zoneService = zoneService;
            _weredaService = weredaService;

            _userService = userService;
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OwnerReportDto), 200)]

        public async Task<IActionResult> GetAll(int id)
        {
            var owners = await _ownerService.GetById(id);



            var country = await _countryService.GetById(owners.Data.CountryId);
            if (country == null || country.Data == null)
            {
                return NotFound("country not found.");
            }
            var region = await _regionService.GetById(owners.Data.RegionId);
            if (region == null || region.Data == null)
            {
                return NotFound("region  not found.");
            }
            var zone = await _zoneService.GetById(owners.Data.ZoneId);
            if (zone == null || zone.Data == null)
            {
                return NotFound("zone  not found.");
            }
            var wereda = await _weredaService.GetById(owners.Data.WeredaId);
            if (wereda == null || wereda.Data == null)
            {
                return NotFound("wereda not found.");
            }



            OwnerReportDto record = new()
            {

                Name = $"{owners.Data.FristName} {owners.Data.MiddleName} {owners.Data.LastName}",
                Region = region?.Data?.LocalLanguageDescription ?? "",
                Zone = zone?.Data?.LocalLanguageDescription ?? "",
                Wereda = wereda?.Data?.LocalLanguageDescription ?? "",
                HouseNumber = owners.Data.HouseNumber,
                Kebele = owners.Data.KebeleName,
                Phone = owners.Data.PhoneNumber,
                OwnerStatus = owners.Data.IsOwnerChangining,
            };







            return Ok(record);
        }




    }
}




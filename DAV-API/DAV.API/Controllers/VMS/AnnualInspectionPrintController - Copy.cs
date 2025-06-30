using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Serilog;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Application.Services.VMSServices;
using DAV.Application.Services.VMSServices.VMSSettingServices;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Services.LMSServices.ExaminationService.Schedule;
using DAV.Application.Services.LMSSrvices;
using DAV.Application.Services.LMSSrvices.ApplicantRegistrationService;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.LMSSrvices.ExaminationService;
using DAV.Application.Services.Settings;
using DAV.Client.Models.LMS.ApplicantRegistration;
using DAV.Domain.Common;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using DAV.Domain.ReadModel;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Drawing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Serilog.Parsing;
using Castle.Components.DictionaryAdapter.Xml;
namespace DAV.API.Controllers.VMS
{
    [Route("api/annual-inspection/print")]
    [ApiController]
    public class AnnualInspectionPrintController : BaseController
    {
        private readonly IAnnualInspectionService _annualInspectionService;
        private readonly IVehiclePlateCategoryService _categoryService;
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IVehicleModelService _modelTypeService;
        private readonly IPlateNumberIssuanceService _plateNumberIssuanceService;
        private readonly IVehicleRegistrationService _registrationService;
        private readonly IVehicleTypeService _vehicleTypeService;
        private readonly IVehicleInspectionService _vehicleInspectionService;
        private readonly string _headerPhotoPath;

        public AnnualInspectionPrintController(
            IAnnualInspectionService annualInspectionService,
            IVehicleInspectionService vehicleInspectionService,
            IPlateNumberIssuanceService plateNumberIssuanceService,
            IVehicleRegistrationService registrationService,
            IVehicleTypeService vehicleTypeService,
            IVehiclePlateCategoryService vehiclePlateCategoryService,
            IWebHostEnvironment hostEnvironment,
            IVehicleModelService modelService)
        {
            _annualInspectionService = annualInspectionService;
            _vehicleInspectionService = vehicleInspectionService;
            _plateNumberIssuanceService = plateNumberIssuanceService;
            _registrationService = registrationService;
            _vehicleTypeService = vehicleTypeService;
            _categoryService = vehiclePlateCategoryService;
            _hostEnvironment = hostEnvironment;
            _modelTypeService = modelService;


            //_headerPhotoPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "uploads", "BoloLogo", "AnnualInspectionBolo.jpg");
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FileResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetInspectionPrint(int id)
        {
            try
            {
                var inspection = await _annualInspectionService.GetCurrentInspection(id);
                if (inspection == null) return BadRequest("Annual inspection not found.");

                var registration = await _registrationService.GetById(inspection.VehicleRegistrationId);
                var plate = await _plateNumberIssuanceService.GetCurrentPlate(inspection.VehicleRegistrationId);
                var vehicleDetails = await _vehicleInspectionService.GetCurrentvehicle(inspection.VehicleRegistrationId);

                var printData = new AnnualInspectionPrintDto
                {
                    //LicenseHeaderPhotoUrl = _headerPhotoPath,
                    VehicleRegistrationId = inspection.VehicleRegistrationId,
                    InspectionDate = inspection.InspectionDate.Value,
                    AnnualVehicleInspectionId = inspection.AnnualInspectionId,
                    FullPlateNumber = plate?.FullPlateNumber ?? "N/A",
                    EngineNumber = registration?.Data?.EngineNumber ?? "N/A",
                    ChassisNumber = registration?.Data?.ChassisNumber ?? "N/A",
                    VehicelCatagory = (await _categoryService.GetList())
                        .FirstOrDefault(c => c.VehiclePlateCategoryId == vehicleDetails.VehiclePlateCategoryId)?
                        .LocalLanguageDescription ?? "N/A",
                    VehicleType = (await _vehicleTypeService.GetList())
                        .FirstOrDefault(t => t.VehicleTypeId == vehicleDetails.VehicleTypeId)?
                        .LocalLanguageDescription ?? "N/A",
                    VehicleModel = (await _modelTypeService.GetList())
                        .FirstOrDefault(t => t.VehicleModelId == vehicleDetails?.VehicleModelId)?.Model ?? "N/A",
                    LoadAmount = vehicleDetails?.LoadAmount ?? 0,
                    LoadSize = vehicleDetails?.LoadSize ?? 0,
                    UnitMeasurement = (await _vehicleTypeService.GetList())
                        .FirstOrDefault(t => t.VehicleTypeId == vehicleDetails?.UnitMeasurementId)?
                        .UnitPOfMeasurement ?? "N/A"
                };

                var document = new AnnualInspectionDocument(printData);
                byte[] pdfBytes = document.GeneratePdf();

                return File(pdfBytes, "application/pdf", $"annual-inspection-{id}.pdf");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error generating annual inspection print for ID {InspectionId}", id);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }

    public class AnnualInspectionDocument : IDocument
    {
        private readonly AnnualInspectionPrintDto _data;

        public AnnualInspectionDocument(AnnualInspectionPrintDto data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(10.5f, 13.5f, Unit.Centimetre); // Fixed Page Size
                page.Margin(0); // No Margins for Exact Positioning
                page.DefaultTextStyle(x => x.FontSize(4).FontColor(Colors.Black)); // Small Font Size

                ComposeContent(page);
            });
        }

        private void ComposeContent(PageDescriptor page)
        {
            page.Content()
                .AlignLeft()
                .PaddingTop(5.3f, Unit.Centimetre)  // Exact Start Height
                .PaddingLeft(5.6f, Unit.Centimetre) // Exact Start Width
                .Column(column =>
                {
                    float rowGap = 0.4f; // Fixed Row Gap
                    column.Spacing(rowGap, Unit.Centimetre);

                    column.Item().Text($"{_data.VehicelCatagory}");
                    column.Item().Text($"{_data.FullPlateNumber}");
                    column.Item().Text($"{_data.ChassisNumber}");
                    column.Item().Text($"{_data.EngineNumber}");
                    column.Item().Text($"{_data.VehicleType}");
                    column.Item().Text($"{_data.LoadAmount ?? _data.LoadSize} {_data.UnitMeasurement}");
                });
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public byte[] GeneratePdf()
        {
            using var stream = new MemoryStream();
            var document = Document.Create(Compose);
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}
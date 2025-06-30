//using DAV.Application.Common.ApiResponse;
//using DAV.Application.Dtos.VMS.VMSSetting;
//using DAV.Application.Services.VMSServices;
//using DAV.Application.Services.VMSServices.VMSSettingServices;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Hosting;
//using QRCoder;
//using QuestPDF.Fluent;
//using QuestPDF.Helpers;
//using QuestPDF.Infrastructure;
//using Serilog;
//using System;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using static System.Net.Mime.MediaTypeNames;
//using SkiaSharp;
//using QuestPDF.Drawing;
//using DAV.Application.Dtos.VMS;

//namespace DAV.API.Controllers.VMS
//{
//    [Route("api/annual-inspection/print")]
//    [ApiController]
//    public class AnnualInspectionPrintController : BaseController
//    {
//        private readonly IAnnualInspectionService _annualInspectionService;
//        private readonly IPlateNumberIssuanceService _plateNumberIssuanceService;
//        private readonly IVehicleInspectionService _vehicleInspectionService;
//        private readonly IVehicleRegistrationService _registrationService;
//        private readonly IVehiclePlateCategoryService _categoryService;
//        private readonly IVehicleTypeService _vehicleTypeService;
//        private readonly IVehicleModelService _modelTypeService;
//        private readonly IWebHostEnvironment _hostEnvironment;

//        public AnnualInspectionPrintController(
//            IAnnualInspectionService annualInspectionService,
//            IVehicleInspectionService vehicleInspectionService,
//            IPlateNumberIssuanceService plateNumberIssuanceService,
//            IVehicleRegistrationService registrationService,
//            IVehicleTypeService vehicleTypeService,
//            IVehiclePlateCategoryService vehiclePlateCategoryService,
//            IWebHostEnvironment hostEnvironment,
//            IVehicleModelService modelService)
//        {
//            _annualInspectionService = annualInspectionService;
//            _vehicleInspectionService = vehicleInspectionService;
//            _plateNumberIssuanceService = plateNumberIssuanceService;
//            _registrationService = registrationService;
//            _vehicleTypeService = vehicleTypeService;
//            _categoryService = vehiclePlateCategoryService;
//            _hostEnvironment = hostEnvironment;
//            _modelTypeService = modelService;
//        }

////        [HttpGet("{id}")]
////        [ProducesResponseType(typeof(FileResult), 200)]
////        [ProducesResponseType(400)]
////        [ProducesResponseType(500)]
////        public async Task<IActionResult> GetInspectionPrint(int id)
////        {
////            try
////            {
////                var inspection = await _annualInspectionService.GetCurrentInspection(id);
////                if (inspection == null)
////                {
////                    return BadRequest("Annual inspection not found.");
////                }

////                var registration = await _registrationService.GetById(inspection.VehicleRegistrationId);
////                var plate = await _plateNumberIssuanceService.GetCurrentPlate(inspection.VehicleRegistrationId);
////                var vehicleDetails = await _vehicleInspectionService.GetCurrentvehicle(inspection.VehicleRegistrationId);

////                var printData = new AnnualInspectionPrintDto
////                {
////                    VehicleRegistrationId = inspection.VehicleRegistrationId,

////                    InspectionDate = inspection.InspectionDate.Value,
////                    AnnualVehicleInspectionId = inspection.AnnualInspectionId,
////                    FullPlateNumber = plate?.FullPlateNumber ?? "N/A",
////                    EngineNumber = registration?.Data.EngineNumber ?? "N/A",
////                    ChassisNumber = registration?.Data.ChassisNumber ?? "N/A",
////                    //LoadSize = vehicleDetails?.LoadSize ?? 0,
////                    // LoadAmount = vehicleDetails?.LoadAmount ?? 0,
////                    VehicelCatagory = (await _categoryService.GetList())
////                        .FirstOrDefault(c => c.VehiclePlateCategoryId == vehicleDetails.VehiclePlateCategoryId)?.LocalLanguageDescription ?? "N/A",
////                    VehicleType = (await _vehicleTypeService.GetList())
////                        .FirstOrDefault(t => t.VehicleTypeId == vehicleDetails.VehicleTypeId)?.LocalLanguageDescription ?? "N/A",
////                    VehicleModel = (await _modelTypeService.GetList())
////                        .FirstOrDefault(t => t.VehicleModelId == vehicleDetails?.VehicleModelId)?.Model ?? "N/A",
////                    LoadAmount = (await _modelTypeService.GetList())
////                             .FirstOrDefault(t => t.VehicleModelId == vehicleDetails?.VehicleModelId)?.LoadAmount ?? 0, // Default to 0 if null

////                    LoadSize = (await _modelTypeService.GetList())

////                             .FirstOrDefault(t => t.VehicleModelId == vehicleDetails?.VehicleModelId)?.LoadSize ?? 0, // Default to 0 if null
////                    UnitMeasurement = (await _vehicleTypeService.GetList())

////                             .FirstOrDefault(t => t.VehicleTypeId == vehicleDetails?.UnitMeasurementId)?.UnitPOfMeasurement ?? "N/A" // Default to 0 if null
////                };

////                var document = new AnnualInspectionDocument(printData);
////                var pdfBytes = document.GeneratePdf();
////                return File(pdfBytes, "application/pdf", $"annual-inspection-{id}.pdf");
////            }
////            catch (Exception ex)
////            {
////                Log.Error(ex, "Error generating annual inspection print");
////                return StatusCode(500, "Internal server error");
////            }
////        }
////    }
////    // ... (rest of the controller code remains the same)
////    public class AnnualInspectionDocument : IDocument
////    {
////        private readonly AnnualInspectionPrintDto _data;
////        private readonly SKTypeface _ethiopicFont;
////        public AnnualInspectionDocument(AnnualInspectionPrintDto data)
////        {
////            _data = data;
////              _ethiopicFont = SKTypeface.FromFile("wwwroot/fonts/NotoSansEthiopic-Regular.ttf"); 
////        }

////        public void Compose(IDocumentContainer container)
////        {
////            container.Page(page =>
////            {
////                page.Size(PageSizes.A4);
////                page.Margin(2, Unit.Centimetre);
////                page.DefaultTextStyle(x => x.FontSize(10));
////                page.Content().AlignCenter().Image(byteGenerateInspectionForm());
////            });
////        }

////        private Byte[] byteGenerateInspectionForm()
////        {
////            int imageSize = 700;
////            using SKBitmap bitmap = new SKBitmap(imageSize, imageSize);
////            using SKCanvas canvas = new SKCanvas(bitmap);
////            canvas.Clear(SKColors.White);

////            DrawSeal(canvas, imageSize / 2, imageSize / 2 - 100, 140);
////            DrawFormFields(canvas, imageSize / 2, imageSize / 2 + 50);
////            DrawBarcode(canvas, _data);

////            // --- Add Date Range ---
////            DrawDateRange(canvas, imageSize / 2, imageSize / 2 - 100, 140);
////            SKPaint paint = new SKPaint
////            {
////                Color = SKColors.Black,
////                TextSize = 20, // Adjust text size for visibility
////                IsAntialias = true
////            };
////            DrawVehicleIdOnOuterCircle(canvas, imageSize / 2, imageSize / 2, 150, paint); // Adjust outer radius as needed

////            // --- End of Date Range ---
////            using MemoryStream memoryStream = new MemoryStream();
////            bitmap.Encode(memoryStream, SKEncodedImageFormat.Png, 100);
////            return memoryStream.ToArray();
////        }
////        private void DrawDateRange(SKCanvas canvas, float centerX, float centerY, float radius)
////        {
////            using SKPaint datePaint = new SKPaint
////            {
////                Typeface = _ethiopicFont, // Add font here
////                Color = SKColors.Black,
////                TextSize = 16,
////                IsAntialias = true
////            };

////            // Convert to Ethiopian date format
////            string ethiopianStartDate = XAPI.EthiopicDateTime.GetEthiopicDate(
////                _data.InspectionDate.Value.Day,
////                _data.InspectionDate.Value.Month,
////                _data.InspectionDate.Value.Year
////            );

////            string ethiopianEndDate = XAPI.EthiopicDateTime.GetEthiopicDate(
////                _data.InspectionDate.Value.AddYears(1).AddDays(-1).Day,
////                _data.InspectionDate.Value.AddYears(1).AddDays(-1).Month,
////                _data.InspectionDate.Value.AddYears(1).AddDays(-1).Year
////            );

////            string dateRange = $"{ethiopianStartDate} - {ethiopianEndDate}";

////            float textRadius = radius + 65; // Closer to the circle
////            float startAngle = 450; // Start slightly off bottom-center
////            float angleStep = 160f / dateRange.Length; // Reduce spacing for compact text

////            for (int i = 0; i < dateRange.Length; i++)
////            {
////                float angle = startAngle - (i - dateRange.Length / 2f) * angleStep; // Anti-clockwise movement

////                float x = centerX + textRadius * (float)Math.Cos(angle * Math.PI / 180);
////                float y = centerY + textRadius * (float)Math.Sin(angle * Math.PI / 180);

////                canvas.Save();
////                canvas.Translate(x, y);
////                canvas.RotateDegrees(angle - 90); // Rotate each character correctly
////                canvas.DrawText(dateRange[i].ToString(), 0, 0, datePaint);
////                canvas.Restore();
////            }
////        }


////        private void DrawFormFields(SKCanvas canvas, float centerX, float centerY)
////        {
////            using SKPaint textPaint = new SKPaint { Color = SKColors.Black, TextSize = 12, IsAntialias = true };
////            using SKPaint linePaint = new SKPaint { Color = SKColors.Black, StrokeWidth = 1, IsAntialias = true };

////            float startY = centerY - 200;
////            float startX = centerX - 100;

////            string ethiopianDate = XAPI.EthiopicDateTime.GetEthiopicDate(DateTime.Now.Day, DateTime.Now.Month, DateTime.Now.Year);
////            string[] dateParts = ethiopianDate.Split('/');
////            string ethiopianYear = dateParts[2];
////            string ethiopianYearGeez = ConvertToGeez(ethiopianYear);

////            canvas.DrawText($"{ethiopianYear} EC", startX - 20, startY - 30, textPaint);
////            canvas.DrawText($" {ethiopianYearGeez}", startX + 170, startY - 30, textPaint);
////            canvas.DrawText(" ዓ/ም:", startX + 205, startY - 30, textPaint);
////            canvas.DrawText("1. ሞዴል:", startX, startY, textPaint);
////            canvas.DrawLine(startX + 60, startY + 5, startX + 200, startY + 5, linePaint);
////            canvas.DrawText(_data.VehicleModel, startX + 100, startY, textPaint);

////            startY += 25;
////            canvas.DrawText("2. የሰሌዳ ቁጥር:", startX, startY, textPaint);
////            canvas.DrawLine(startX + 100, startY + 5, startX + 200, startY + 5, linePaint);
////            canvas.DrawText(_data.FullPlateNumber, startX + 100, startY, textPaint);

////            startY += 25;
////            canvas.DrawText(" ኢት:", startX - 40, startY +4, textPaint);

////            canvas.DrawText("3. የሻንሲ ቁጥር:", startX, startY, textPaint);
////            canvas.DrawLine(startX + 100, startY + 5, startX + 200, startY + 5, linePaint);
////            canvas.DrawText(_data.ChassisNumber, startX + 100, startY, textPaint);
////            canvas.DrawText(" ETH:", startX +225, startY +4, textPaint);

////            startY += 25;
////            canvas.DrawText("4. የሞተር ቁጥር:", startX, startY, textPaint);
////            canvas.DrawLine(startX + 100, startY + 5, startX + 200, startY + 5, linePaint);
////            canvas.DrawText(_data.EngineNumber, startX + 100, startY, textPaint);

////            startY += 25;
////            canvas.DrawText("5. የተሰ/ዓይነት:", startX, startY, textPaint);
////            canvas.DrawLine(startX + 100, startY + 5, startX + 200, startY + 5, linePaint);
////            canvas.DrawText(_data.VehicleType, startX + 100, startY, textPaint);

////            startY += 25;
////            canvas.DrawText("6. የጭነት መጠን:", startX, startY, textPaint);
////            canvas.DrawLine(startX + 100, startY + 5, startX + 200, startY + 5, linePaint);

////            float loadAmount = _data.LoadAmount ?? 0;
////            float loadSize = _data.LoadSize ?? 0;

////            float valueToDisplay = loadAmount > 0 ? loadAmount : loadSize;

////            canvas.DrawText(valueToDisplay.ToString("N2"), startX + 100, startY, textPaint);
////            canvas.DrawText(_data.UnitMeasurement, startX + 150, startY, textPaint);

////            startY += 25;
////            canvas.DrawText("№  1  8  3  4  3  2", startX+50, startY, textPaint);
////        }
////        private string ConvertToGeez(string number)
////        {
////            Dictionary<char, char> geezNumbers = new Dictionary<char, char>
////    {
////        {'0', '0'}, // No Geez equivalent for zero, but you can leave it
////        {'1', '፩'}, {'2', '፪'}, {'3', '፫'}, {'4', '፬'},
////        {'5', '፭'}, {'6', '፮'}, {'7', '፯'}, {'8', '፰'}, {'9', '፱'}
////    };

////            return new string(number.Select(c => geezNumbers.ContainsKey(c) ? geezNumbers[c] : c).ToArray());
////        }

////        private void DrawSeal(SKCanvas canvas, float centerX, float centerY, float radius)
////        {
////            const float circleSpacing = 30f;
////            float mainRadius = radius + 50;

////            using var circlePaint = new SKPaint
////            {
////                Color = SKColors.Gray,
////                IsAntialias = true,
////                Style = SKPaintStyle.Stroke,
////                StrokeWidth = 3
////            };

////            canvas.DrawCircle(centerX, centerY, mainRadius, circlePaint);

////            canvas.DrawCircle(centerX, centerY, mainRadius - circleSpacing, circlePaint);

////            using var textPaint = new SKPaint
////            {
////                Color = SKColors.Black,
////                TextSize = 14,
////                IsAntialias = true,
////                TextSkewX = -0.3f
////            };

////            float textRadius = mainRadius - (circleSpacing / 2);
////            RectangularText(canvas, centerX, centerY, textRadius, " የኢፌድሪ የትራንስፖርት እና ሎጂስቲክስ ሚኒስተር FDRE MINISTRY OF TRANSPORT & LOGISTICS", textPaint);
////        }

////        private void RectangularText(SKCanvas canvas, float centerX, float centerY, float radius, string text, SKPaint paint)
////        {
////            var textBounds = new SKRect();
////            paint.Typeface = _ethiopicFont;
////            paint.MeasureText(text, ref textBounds);

////            float textWidth = textBounds.Width;
////            float charWidth = textWidth / text.Length;

////            float angleStep = 360f / text.Length;
////            float currentAngle = -173f;

////            for (int i = 0; i < text.Length; i++)
////            {
////                float x = centerX + radius * (float)Math.Cos(currentAngle * Math.PI / 180);
////                float y = centerY + radius * (float)Math.Sin(currentAngle * Math.PI / 180);

////                canvas.Save();
////                canvas.Translate(x, y);
////                canvas.RotateDegrees(currentAngle + 90);
////                canvas.DrawText(text[i].ToString(), 0, 0, paint);
////                canvas.Restore();

////                currentAngle += angleStep;
////            }
////        }
////        private void DrawVehicleIdOnOuterCircle(SKCanvas canvas, float centerX, float centerY, float outerRadius, SKPaint paint)
////        {
////            // Construct the vehicleId string
////            string vehicleId = $"{_data.VehicleRegistrationId}-{_data.AnnualVehicleInspectionId}";

////            var textBounds = new SKRect();
////            paint.MeasureText(vehicleId, ref textBounds);
////            float textRadius = outerRadius + 140; // Closer to the circle
////            float textWidth = textBounds.Width;

////            float angleStep = 80f / vehicleId.Length; // Adjust angle step to cover the upper half
////            float currentAngle = -130f; // Start from the left side (upper part)

////            for (int i = 0; i < vehicleId.Length; i++)
////            {
////                float x = centerX + textRadius * (float)Math.Cos(currentAngle * Math.PI / 180);
////                float y = centerY + textRadius * (float)Math.Sin(currentAngle * Math.PI / 180);

////                canvas.Save();
////                canvas.Translate(x, y);
////                canvas.RotateDegrees(currentAngle + 90); // Rotate to align text along the curve
////                canvas.DrawText(vehicleId[i].ToString(), 0, 0, paint);
////                canvas.Restore();

////                // Move clockwise (increment angle with a small gap between characters)
////                currentAngle += angleStep;
////            }
////        }


////        private void DrawBarcode(SKCanvas canvas, AnnualInspectionPrintDto data)
////        {
////            string barcodeContent = $"{data.VehicleRegistrationId}{data.AnnualVehicleInspectionId}";

////            float circleRadius = 140; // Should match your seal radius
////            SKPoint circleCenter = new SKPoint(350, 400); // Adjust based on your document layout

////            int barCount = barcodeContent.Length;
////            float maxBarWidth = (circleRadius * 1.1f) / barCount; // Scale bars to fit better

////            float barWidth = maxBarWidth * 0.6f;
////            float totalBarcodeWidth = barCount * barWidth;

////            float startX = circleCenter.X - totalBarcodeWidth / 2;

////            float textY = 370; // Position text slightly above the barcode
////            float startY = textY ; // Move barcode slightly lower

////            using var textPaint = new SKPaint
////            {
////                Color = SKColors.Black,
////                TextSize = 14,
////                IsAntialias = true,
////                TextAlign = SKTextAlign.Center
////            };

////            // Draw each character separately, spaced evenly with the bars
////            for (int i = 0; i < barCount; i++)
////            {
////                float charX = startX + (i * barWidth);
////                canvas.DrawText(barcodeContent[i].ToString(), charX, textY, textPaint);
////            }

////            using var barPaint = new SKPaint
////            {
////                Color = SKColors.Black,
////                StrokeWidth = barWidth * 0.6f,
////                IsAntialias = true
////            };

////            for (int i = 0; i < barCount; i++)
////            {
////                float x = startX + (i * barWidth);
////                float barHeight = circleRadius * 0.12f * (barcodeContent[i] % 2 == 0 ? 0.8f : 1f); // Reduce height

////                float barTop = startY;
////                float barBottom = barTop + barHeight;

////                if (IsPointInCircle(x, barBottom, circleCenter, circleRadius - 15))
////                {
////                    canvas.DrawLine(x, barTop, x, barBottom, barPaint);
////                }
////            }
////        }


////        // Helper method to get the bottom Y-coordinate of the text
////        private float GetTextBottomY(SKCanvas canvas, string text, SKPoint position, SKPaint paint)
////        {
////            SKRect textBounds = new SKRect();
////            paint.MeasureText(text, ref textBounds);
////            return position.Y + textBounds.Height;
////        }

////        private bool IsPointInCircle(float x, float y, SKPoint center, float radius)
////        {
////            float dx = x - center.X;
////            float dy = y - center.Y;
////            return (dx * dx + dy * dy) <= (radius * radius);
////        }
////    }
////}
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class DocumentVerificationReportController : ControllerBase
    {
        [HttpPost("GenerateReport")]
        public async Task<IActionResult> GenerateReport([FromBody] DocumentVerificationParamDto parameters)
        {
            // Step 1: Validate Parameters
            if (parameters == null || parameters.FromDate > parameters.UpToDate)
            {
                return BadRequest("Invalid parameters provided.");
            }

            // Step 2: Fetch or Generate the Read DTO Data
            var data = await FetchReportDataAsync(parameters);

            // Step 3: Generate the PDF
            var pdfBytes = GeneratePdf(data);

            // Step 4: Return the PDF as a File
            return File(pdfBytes, "application/pdf", "DocumentVerificationReport.pdf");
        }

        private async Task<List<DocumentVerificationReadModelDto>> FetchReportDataAsync(DocumentVerificationParamDto parameters)
        {
            // Simulate fetching or generating data based on parameters
            // Replace this with your actual data retrieval logic
            return await Task.FromResult(new List<DocumentVerificationReadModelDto>
            {
                new DocumentVerificationReadModelDto
                {
                    ListTodo = "Check documents",
                    Plan = "Verify ownership papers",
                    Action = "Completed",
                    ActionPercent = "100%",
                    Description = "All documents are verified"
                },
                new DocumentVerificationReadModelDto
                {
                    ListTodo = "Inspect vehicles",
                    Plan = "Visual inspection for damages",
                    Action = "In Progress",
                    ActionPercent = "50%",
                    Description = "Half of the vehicles inspected"
                }
            });
        }

        private byte[] GeneratePdf(List<DocumentVerificationReadModelDto> data)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);
                    page.Content().Table(table =>
                    {
                        // Define columns
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(50); // Row Number
                            columns.RelativeColumn(); // ListTodo
                            columns.RelativeColumn(); // Plan
                            columns.RelativeColumn(); // Action
                            columns.RelativeColumn(); // ActionPercent
                            columns.RelativeColumn(); // Description
                        });

                        // Add header row with borders
                        table.Header(header =>
                        {
                            header.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text("No").Bold();
                            header.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text("List Todo").Bold();
                            header.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text("Plan").Bold();
                            header.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text("Action").Bold();
                            header.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text("Action Percent").Bold();
                            header.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text("Description").Bold();
                        });

                        // Add data rows with borders
                        for (int i = 0; i < data.Count; i++)
                        {
                            var item = data[i];
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text((i + 1).ToString());
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text(item.ListTodo ?? string.Empty);
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text(item.Plan ?? string.Empty);
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text(item.Action ?? string.Empty);
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text(item.ActionPercent ?? string.Empty);
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(5).Text(item.Description ?? string.Empty);
                        }
                    });
                });
            });

            return document.GeneratePdf();
        }
    }

    // Parameter DTO
    public class DocumentVerificationParamDto
    {
        public DateTime FromDate { get; set; }
        public DateTime UpToDate { get; set; }
        public int FromDay { get; set; }
        public int FromMonth { get; set; }
        public int FromYear { get; set; }
        public int UpToDay { get; set; }
        public int UpToMonth { get; set; }
        public int UpToYear { get; set; }
    }

    // Read DTO
    public class DocumentVerificationReadModelDto
    {
        public string? ListTodo { get; set; }
        public string? Plan { get; set; }
        public string? Action { get; set; }
        public string? ActionPercent { get; set; }
        public string? Description { get; set; }
    }
}

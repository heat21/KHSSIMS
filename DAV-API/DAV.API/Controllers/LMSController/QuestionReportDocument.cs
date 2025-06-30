using DAV.Application.Dtos.LMS.ExaminationDtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;

public class QuestionReportDocument : IDocument
{
    private readonly List<QuestionDto> _questions;

    public QuestionReportDocument(List<QuestionDto> questions)
    {
        _questions = questions;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container
            .Page(page =>
            {
                page.Margin(20);
                page.Size(PageSizes.A4);
                page.Header()
                    .Text("Question Report")
                    .FontSize(20)
                    .Bold()
                    .AlignCenter();

                page.Content().PaddingVertical(10).Column(column =>
                {
                    foreach (var question in _questions)
                    {
                        column.Item().Text($"Question ID: {question.QuestionId}");
                        column.Item().Text($"Question Text: {question.TextQuestion}");

                        column.Item().Text("Choices:");
                        if (!string.IsNullOrEmpty(question.Choice1Text))
                            column.Item().Text($"1. {question.Choice1Text}");
                        if (!string.IsNullOrEmpty(question.Choice2Text))
                            column.Item().Text($"2. {question.Choice2Text}");
                        if (!string.IsNullOrEmpty(question.Choice3Text))
                            column.Item().Text($"3. {question.Choice3Text}");
                        if (!string.IsNullOrEmpty(question.Choice4Text))
                            column.Item().Text($"4. {question.Choice4Text}");

                        column.Item().PaddingBottom(10);
                    }
                });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.Now.ToString("yyyy-MM-dd"));
                    });
            });
    }
}

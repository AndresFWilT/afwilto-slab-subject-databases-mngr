using Domain.Ports.In;
using Domain.Ports.Out;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Adapters.Out.Pdf;

public sealed class QuestPdfCertificateGenerator : ICertificateGenerator
{
    static QuestPdfCertificateGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public Task<byte[]> GenerateCertificate(CertificateData data)
    {
        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Content().Column(col =>
                {
                    col.Item().Text("Faculty of Arts").FontSize(16).Bold().AlignCenter();
                    col.Item().Text($"Director: {data.DirectorName}").AlignCenter();
                    col.Item().PaddingTop(20).Text("This certifies that").AlignCenter();
                    col.Item().PaddingTop(10).Text(data.StudentName).FontSize(20).Bold().AlignCenter();
                    col.Item().Text($"Student Code: {data.StudentCode}").AlignCenter();
                    col.Item().PaddingTop(10).Text(
                        $"participated in the play \"{data.PlayTitle}\" as \"{data.CharacterName}\" " +
                        $"during the academic period {data.TermDescription}.").AlignCenter();
                    col.Item().PaddingTop(40).Text($"Signed: {data.DirectorName}").AlignCenter();
                    col.Item().Text($"ID: {data.DirectorIdNumber}").AlignCenter();
                    col.Item().Text(data.FacultyName).AlignCenter();
                });
            });
        }).GeneratePdf();

        return Task.FromResult(pdf);
    }

    public Task<byte[]> GenerateSettlementReport(SettlementData data)
    {
        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.5f, Unit.Centimetre);
                page.Content().Column(col =>
                {
                    col.Item().Text($"Travel Expense Settlement — {data.PlayTitle}").FontSize(16).Bold();
                    col.Item().Text($"Director: {data.EmployeeName} | ID: {data.EmployeeIdNumber}");
                    col.Item().Text($"Period: {data.StartDate} to {data.EndDate}");
                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(2);
                            cols.RelativeColumn(1);
                            cols.RelativeColumn(1);
                            cols.RelativeColumn(1);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Student").Bold();
                            header.Cell().Text("Code").Bold();
                            header.Cell().Text("Sessions").Bold();
                            header.Cell().Text("Hours").Bold();
                        });
                        foreach (var e in data.Entries)
                        {
                            table.Cell().Text(e.FullName);
                            table.Cell().Text(e.StudentCode);
                            table.Cell().Text(e.SessionCount.ToString());
                            table.Cell().Text(e.TotalHours.ToString());
                        }
                    });
                });
            });
        }).GeneratePdf();

        return Task.FromResult(pdf);
    }
}

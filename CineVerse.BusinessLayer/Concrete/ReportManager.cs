using CineVerse.BusinessLayer.Abstract;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CineVerse.BusinessLayer.Concrete
{
    public class ReportManager : IReportService
    {
        public byte[] TCreateMovieReport()
        {
            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(column =>
                    {
                        column.Item().Text("CineVerse Film Raporu").FontSize(20).Bold();
                        column.Item().Text($"Rapor tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
                    });

                    page.Content().PaddingVertical(15).Text("Film tablosu buraya gelecek.");

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();
        }
    }
}
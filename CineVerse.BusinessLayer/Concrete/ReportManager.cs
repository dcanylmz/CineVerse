using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CineVerse.BusinessLayer.Concrete
{
    public class ReportManager : IReportService
    {
        private readonly IMovieDal _movieDal;

        public ReportManager(IMovieDal movieDal)
        {
            _movieDal = movieDal;
        }

        public byte[] TCreateMovieReport()
        {
            var movies = _movieDal.GetAllMoviesWithGenres()
                .OrderBy(x => x.MovieTitle)
                .ToList();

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
                        column.Item().Text($"Toplam film: {movies.Count}");
                    });

                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Film Adı").Bold();
                            header.Cell().Element(CellStyle).Text("Kategori").Bold();
                            header.Cell().Element(CellStyle).Text("Yayın Tarihi").Bold();
                            header.Cell().Element(CellStyle).Text("Süre").Bold();
                            header.Cell().Element(CellStyle).Text("IMDb").Bold();
                            header.Cell().Element(CellStyle).Text("Durum").Bold();
                        });

                        foreach (var movie in movies)
                        {
                            table.Cell().Element(CellStyle).Text(movie.MovieTitle);
                            table.Cell().Element(CellStyle).Text(movie.Genre?.GenreTitle ?? "-");
                            table.Cell().Element(CellStyle).Text(movie.MovieReleaseDate.ToString("dd.MM.yyyy"));
                            table.Cell().Element(CellStyle).Text($"{movie.MovieDuration} dk");
                            table.Cell().Element(CellStyle).Text(movie.MovieImdbRating.ToString("0.0"));
                            table.Cell().Element(CellStyle).Text(movie.MovieStatus ? "Aktif" : "Pasif");
                        }
                    });
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();
        }
        private static IContainer CellStyle(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(5)
                .PaddingHorizontal(4);
        }
    }
}
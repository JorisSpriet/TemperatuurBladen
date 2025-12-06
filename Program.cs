using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;


var year = int.Parse(args[0]);
var months = new [] { "januari", "februari", "maart", 
    "april", "mei", "juni",
    "juli","augustus","september",
    "oktober","november","december"};

var monthsDates = Enumerable.Range(1,12)
    .Select( m => new { 
        Month = months[m-1], 
        Days = Enumerable.Range(1,31) //)
            .OrderBy(d => d)
            .Select(d => d<=DateTime.DaysInMonth(year,m) ? $"{d:D2}/{m:D2}/{year}" : "")
            .ToArray()})
    .ToList();
/*
for(int m=1;m<=12;m++)
{
    var datesInMonth = Enumerable.Range(1, DateTime.DaysInMonth(year, m))
    .Select(day => new DateTime(year, month, day));
}*/

QuestPDF.Settings.License = LicenseType.Community;

// Sample data - replace with your real data
var items = Enumerable.Range(1, 150) // 150 rows → will span multiple pages
    .Select(i => new
    {
        Name = $"Product {i}",
        Price = $"${i * 12.34:0.00}"
    })
    .ToList();


Document.Create(document =>
{
    foreach(var monthDate in monthsDates)
    {
        document.Page( page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1.5f, Unit.Centimetre);
            page.DefaultTextStyle(x => x.FontSize(10));

            page.Header()
                .Text($"Controle Frigotemperatuur :  {monthDate.Month} {year}")
                .FontSize(20).Bold();

           page.Content()
            .PaddingVertical(5)
            .Table(table =>
            {
                // Define columns
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(250); // Date column
                    columns.ConstantColumn(125);    // Temp column
                    columns.RelativeColumn();    // Paraph column
                });

                // Table header (appears only once, but you can repeat it per page if desired)
                table.Header(header =>
                {
                    header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2).Padding(5).Text("Datum").Bold();
                    header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2).Padding(5).Text("Temperatuur").Bold().AlignRight();
                    header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2).Padding(5).Text("Paraaf").Bold().AlignRight();
                });

                // Table rows - this will automatically split across pages
                foreach (var d in monthDate.Days)
                {
                    table.Cell().Border(0.5f, Colors.Black).Padding(5).Text(d);
                    table.Cell().Border(0.5f, Colors.Black).Padding(5).Text("");                                        
                    table.Cell().Border(0.5f, Colors.Black).Padding(5).Text("");                                        
                }
            });

            page.Footer()
                .AlignCenter() 
                .Text("Apotheek Sigrid Saelens BV - Paardenmarkt 7 - 8970 Poperinge");
        });
        };

    


}).GeneratePdf($"Temperatuurbladen-{year}.pdf");

/*
Document.Create(container =>
{
    container.Page(page =>
    {
        // Page settings
        page.Size(PageSizes.A4);
        page.Margin(40);
        page.PageColor(Colors.White);
        page.DefaultTextStyle(x => x.FontSize(12));

        // Header (title) - appears on every page
        page.Header()
            .Text(text =>
            {
                text.CurrentPageNumber().Paragraph(text => text
                     .Span("Controle Frigotemperatuur ")
                     .FontSize(20)
                     .Bold());

                text.Span("Apotheek Sigrid Saelens BV")
                    .FontSize(16)
                    .Italic();
            });
            //.PaddingBottom(20);

        // Content - the table
        page.Content()
            .PaddingVertical(20)
            .Table(table =>
            {
                // Define columns
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(250); // Name column
                    columns.RelativeColumn();    // Price column (takes remaining space)
                });

                // Table header (appears only once, but you can repeat it per page if desired)
                table.Header(header =>
                {
                    header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2).Padding(5).Text("Datum").Bold();
                    header.Cell().BorderBottom(2).BorderColor(Colors.Grey.Darken2).Padding(5).Text("Temperatuur").Bold().AlignRight();
                });

                // Table rows - this will automatically split across pages
                foreach (var item in items)
                {
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Name);
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Price).AlignRight();
                }
            });

        // Optional footer on every page
        page.Footer()
            .AlignCenter()
            .Text(text =>
            {
                text.Span($"Apotheek Sigrid Saelens BV - {}");
                //text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
            // .FontSize(10)
            // .Italic()
            // .FontColor(Colors.Grey.Medium);
    });
})
.GeneratePdf("multi-page-report.pdf");
*/

// Optional: preview the PDF (only in desktop apps)
// .ShowInPreviewer();

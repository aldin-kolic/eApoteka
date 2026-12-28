using System.Globalization;
using Market.Application.Abstractions;
using Market.Application.Modules.Therapies.Queries.GetPdf;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Market.Infrastructure.Pdf;

/// <summary>
/// PDF terapije (A4, uvijek na bosanskom). Zaglavlje i podnožje se ponavljaju na svakoj stranici.
/// </summary>
public sealed class TherapyPdfGenerator : ITherapyPdfGenerator
{
    private static readonly Color LineColor = Colors.Grey.Lighten1;
    private static readonly Color MutedColor = Colors.Grey.Darken2;

    public byte[] Generate(TherapyPdfData data) =>
        Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(x => x.FontSize(10));

            page.Header().Element(x => DrawHeader(x, data.Pharmacy));
            page.Content().PaddingVertical(15).Element(x => DrawContent(x, data.Therapy));
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Stranica ");
                text.CurrentPageNumber();
                text.Span(" od ");
                text.TotalPages();
            });
        }))
        .GeneratePdf();

    private static void DrawHeader(IContainer container, TherapyPdfPharmacy pharmacy)
    {
        container.BorderBottom(1).BorderColor(LineColor).PaddingBottom(8).Column(column =>
        {
            column.Item().Text(pharmacy.Name).FontSize(14).Bold();
            column.Item().Text($"{pharmacy.Address}, {pharmacy.City}").FontColor(MutedColor);
            column.Item().Text($"{pharmacy.Phone} | {pharmacy.Email}").FontColor(MutedColor);
        });
    }

    private static void DrawContent(IContainer container, TherapyPdfTherapy therapy)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().PaddingBottom(6).Text($"Terapija br. {therapy.Id}").FontSize(18).Bold();

            DrawField(column, "Pacijent", therapy.PatientName);
            DrawField(column, "Datum rođenja", FormatDate(therapy.PatientDateOfBirth));
            DrawField(column, "Doktor", therapy.DoctorName);
            DrawField(column, "Dijagnoza", $"{therapy.DiagnosisCode} - {therapy.Diagnosis}");
            DrawField(column, "Trajanje",
                $"{FormatDate(therapy.StartDate)} - {FormatDate(therapy.EndDate)} (broj dana: {therapy.DurationDays})");

            column.Item().PaddingTop(12).Element(x => DrawItems(x, therapy.Items));

            column.Item().Text("Doziranje je zapisano kao ujutro-podne-naveče. Oznaka \"j.\" znači jedinice (inzulin).")
                .FontSize(9).FontColor(MutedColor);
        });
    }

    private static void DrawField(ColumnDescriptor column, string label, string value)
    {
        column.Item().Row(row =>
        {
            row.ConstantItem(90).Text(label).FontColor(MutedColor);
            row.RelativeItem().Text(value);
        });
    }

    private static void DrawItems(IContainer container, IReadOnlyList<TherapyPdfItem> items)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(3);
                columns.RelativeColumn(2);
                columns.ConstantColumn(65);
                columns.ConstantColumn(45);
                columns.RelativeColumn(3);
            });

            // Table.Header (a ne običan prvi red) da se nazivi kolona ponove kad tabela pređe na novu stranicu
            table.Header(header =>
            {
                foreach (var title in new[] { "Lijek", "Oblik", "Doziranje", "Kutija", "Upute" })
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text(title).Bold();
            });

            foreach (var item in items)
            {
                DrawCell(table, item.MedicineName);
                DrawCell(table, item.MedicineForm);
                DrawCell(table, item.IsDosedInUnits ? $"{item.Dosage} j." : item.Dosage);
                DrawCell(table, item.BoxesNeeded.ToString(CultureInfo.InvariantCulture));
                DrawCell(table, item.Instructions ?? "-");
            }
        });
    }

    private static void DrawCell(TableDescriptor table, string text) =>
        table.Cell().BorderBottom(1).BorderColor(LineColor).Padding(5).Text(text);

    private static string FormatDate(DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}

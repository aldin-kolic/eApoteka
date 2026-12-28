using System.Text;
using Market.Application.Modules.Therapies.Queries.GetPdf;
using Market.Domain.Entities.Medicines;
using Market.Domain.Entities.Therapies;
using Market.Infrastructure.Pdf;
using QuestPDF.Infrastructure;

namespace Market.Tests.TherapyTests.UnitTests;

public class TherapyPdfGeneratorUnitTests
{
    public TherapyPdfGeneratorUnitTests() => QuestPDF.Settings.License = LicenseType.Community;

    [Fact]
    public void Generate_ReturnsPdf()
    {
        var pdf = new TherapyPdfGenerator().Generate(Data(
            Item("Glucophage 500 mg", "film tableta", "1-0-1", false, "Uz obrok, čašu vode i đus: šećer, žvakati, ćevap"),
            Item("Lantus", "otopina za injekciju", "12-0-20", true, null)));

        AssertPdf(pdf);
    }

    /// <summary>QuestPDF baca izuzetak kad sadržaj ne može stati, pa se provjeravaju najduže dozvoljene vrijednosti.</summary>
    [Fact]
    public void Generate_LongestAllowedTexts_DoesNotThrow()
    {
        var items = Enumerable.Range(0, TherapyEntity.Constraints.MaxItems).Select(_ => Item(
            new string('Ž', MedicineEntity.Constraints.NameMaxLength),
            new string('W', MedicineEntity.Constraints.FormMaxLength),
            "99-99-99", true,
            new string('Š', TherapyItemEntity.Constraints.InstructionsMaxLength)));

        AssertPdf(new TherapyPdfGenerator().Generate(Data(items.ToArray())));
    }

    private static void AssertPdf(byte[] pdf) => Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));

    private static TherapyPdfItem Item(string name, string form, string dosage, bool inUnits, string? instructions) => new()
    {
        MedicineName = name, MedicineForm = form, Dosage = dosage,
        IsDosedInUnits = inUnits, BoxesNeeded = 2, Instructions = instructions
    };

    private static TherapyPdfData Data(params TherapyPdfItem[] items) => new()
    {
        Pharmacy = new TherapyPdfPharmacy
        {
            Name = "eApoteka", Address = "Zmaja od Bosne 8", City = "Sarajevo",
            Phone = "+387 33 000 001", Email = "info@eapoteka.local"
        },
        Therapy = new TherapyPdfTherapy
        {
            Id = 1, PatientName = "Selma Kovačević", PatientDateOfBirth = new DateOnly(1988, 4, 12),
            DoctorName = "Amra Hodžić", DiagnosisCode = "E11.9", Diagnosis = "Dijabetes melitus tip 2",
            StartDate = new DateOnly(2026, 12, 23), EndDate = new DateOnly(2027, 3, 22), DurationDays = 90,
            Items = items
        }
    };
}

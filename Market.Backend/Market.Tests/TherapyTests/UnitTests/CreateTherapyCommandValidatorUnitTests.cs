using Market.Application.Modules.Therapies.Commands.Create;

namespace Market.Tests.TherapyTests.UnitTests;

public class CreateTherapyCommandValidatorUnitTests
{
    private static readonly DateOnly Today = new(2026, 12, 23);

    private readonly CreateTherapyCommandValidator _validator = new(new FixedTimeProvider());

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        AssertValid(ValidCommand());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(90)]
    public void Validate_DurationOnLimit_Passes(int days)
    {
        var command = ValidCommand();
        command.DurationDays = days;

        AssertValid(command);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(91)]
    public void Validate_DurationOutOfRange_Fails(int days)
    {
        var command = ValidCommand();
        command.DurationDays = days;

        AssertSingleError(command, "DurationDays");
    }

    [Fact]
    public void Validate_StartDateInFuture_Passes()
    {
        var command = ValidCommand();
        command.StartDate = Today.AddDays(1);

        AssertValid(command);
    }

    [Fact]
    public void Validate_StartDateYesterday_Fails()
    {
        var command = ValidCommand();
        command.StartDate = Today.AddDays(-1);

        AssertSingleError(command, "StartDate");
    }

    [Fact]
    public void Validate_PatientMissing_Fails()
    {
        var command = ValidCommand();
        command.PatientId = 0;

        AssertSingleError(command, "PatientId");
    }

    [Theory]
    [InlineData("")]
    [InlineData("dijabetes")]
    [InlineData("E1")]
    public void Validate_InvalidDiagnosisCode_Fails(string code)
    {
        var command = ValidCommand();
        command.DiagnosisCode = code;

        AssertSingleError(command, "DiagnosisCode");
    }

    [Fact]
    public void Validate_NoItems_Fails()
    {
        var command = ValidCommand();
        command.Items = [];

        AssertSingleError(command, "Items");
    }

    [Fact]
    public void Validate_NullItem_Fails()
    {
        // JSON "items": [null] mora dati 400, a ne NullReferenceException (500)
        var command = ValidCommand();
        command.Items[1] = null!;

        AssertSingleError(command, "Items");
    }

    [Fact]
    public void Validate_TenItems_Passes()
    {
        var command = ValidCommand();
        command.Items = CreateItems(10);

        AssertValid(command);
    }

    [Fact]
    public void Validate_ElevenItems_Fails()
    {
        var command = ValidCommand();
        command.Items = CreateItems(11);

        AssertSingleError(command, "Items");
    }

    [Fact]
    public void Validate_SameMedicineTwice_Fails()
    {
        var command = ValidCommand();
        command.Items[1].MedicineId = command.Items[0].MedicineId;

        AssertSingleError(command, "Items");
    }

    [Fact]
    public void Validate_ItemWithoutMedicine_FailsOnThatItem()
    {
        var command = ValidCommand();
        command.Items[1].MedicineId = 0;

        AssertSingleError(command, "Items[1].MedicineId");
    }

    [Theory]
    [InlineData("")]
    [InlineData("1-1")]
    [InlineData("0-0-0")]
    public void Validate_InvalidDosage_FailsOnThatItem(string dosage)
    {
        var command = ValidCommand();
        command.Items[1].Dosage = dosage;

        AssertSingleError(command, "Items[1].Dosage");
    }

    [Fact]
    public void Validate_InstructionsTooLong_FailsOnThatItem()
    {
        var command = ValidCommand();
        command.Items[0].Instructions = new string('a', 501);

        AssertSingleError(command, "Items[0].Instructions");
    }

    private static CreateTherapyCommand ValidCommand() => new()
    {
        PatientId = 1,
        DiagnosisCode = "E11.9",
        Diagnosis = "Dijabetes melitus tip 2",
        StartDate = Today,
        DurationDays = 30,
        Items = CreateItems(2)
    };

    private static List<CreateTherapyItemDto> CreateItems(int count) =>
        Enumerable.Range(1, count)
            .Select(id => new CreateTherapyItemDto { MedicineId = id, Dosage = "1-0-1" })
            .ToList();

    private void AssertValid(CreateTherapyCommand command)
    {
        Assert.Empty(_validator.Validate(command).Errors);
    }

    private void AssertSingleError(CreateTherapyCommand command, string property)
    {
        var error = Assert.Single(_validator.Validate(command).Errors);
        Assert.Equal(property, error.PropertyName);
        Assert.NotEmpty(error.ErrorMessage);
    }

    /// <summary>"Danas" je uvijek 23.12.2026, da test ne zavisi od stvarnog datuma.</summary>
    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 23, 12, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}

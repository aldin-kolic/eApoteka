using Market.Infrastructure;
using Market.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Market.Tests.ConfigurationTests.UnitTests;

public class DailyStockCheckOptionsUnitTests
{
    [Fact]
    public void MissingSection_UsesDefaults()
    {
        var options = GetOptions(new());

        Assert.True(options.Enabled);
        Assert.Equal(new TimeOnly(7, 0), options.GetRunAt());
    }

    [Theory]
    [InlineData("00:00", 0, 0)]
    [InlineData("06:45", 6, 45)]
    [InlineData("23:59", 23, 59)]
    public void ValidTime_IsRead(string time, int hour, int minute)
    {
        var options = GetOptions(new() { ["DailyStockCheck:Enabled"] = "false", ["DailyStockCheck:Time"] = time });

        Assert.False(options.Enabled);
        Assert.Equal(new TimeOnly(hour, minute), options.GetRunAt());
    }

    [Theory]
    [InlineData("")]
    [InlineData("7:00")]
    [InlineData("24:00")]
    [InlineData("07:60")]
    [InlineData("07:00:00")]
    [InlineData("ujutro")]
    public void InvalidTime_StopsStartup(string time)
    {
        using var provider = BuildProvider(new() { ["DailyStockCheck:Time"] = time });

        // Ovo poziva host pri pokretanju za sve opcije sa ValidateOnStart
        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IStartupValidator>().Validate());

        Assert.Contains("DailyStockCheck:Time", exception.Message);
    }

    private static DailyStockCheckOptions GetOptions(Dictionary<string, string?> settings)
    {
        using var provider = BuildProvider(settings);
        return provider.GetRequiredService<IOptions<DailyStockCheckOptions>>().Value;
    }

    private static ServiceProvider BuildProvider(Dictionary<string, string?> settings)
    {
        // Ostale opcije se provjeravaju u istom pozivu, pa im treba ispravna vrijednost
        settings["ConnectionStrings:Main"] = "Server=test";

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        return (ServiceProvider)new ServiceCollection()
            .AddInfrastructure(configuration, new FakeHostEnvironment("IntegrationTests"))
            .BuildServiceProvider();
    }
}

namespace NovaCore.Storage.UnitTests.Domain.Usage;

public class StorageQuotaConfigurationTests
{
    private static StorageQuotaConfiguration Quota() => StorageQuotaConfiguration.Create(
        Guid.NewGuid(),
        null,
        524_288_000,
        104_857_600);

    [Fact]
    public void Evaluate_ReportsProjectionWithoutReserving()
    {
        var result = Quota().Evaluate(
            104_857_600,
            [5_242_880, 1_048_576]);

        result.Allowed.ShouldBeTrue();
        result.RequestedUsage.ShouldBe(6_291_456);
        result.ProjectedUsage.ShouldBe(111_149_056);
        result.RemainingAfterUpload.ShouldBe(413_138_944);
        result.UsagePercentage.ShouldBe(21.2);
    }

    [Fact]
    public void Evaluate_DeniesWhenProjectionExceedsQuota()
    {
        var result = Quota().Evaluate(
            524_288_000,
            [1]);

        result.Allowed.ShouldBeFalse();
        result.RemainingAfterUpload.ShouldBe(0);
    }

    [Fact]
    public void Evaluate_DeniesFileAboveMaxSize()
    {
        var result = Quota().Evaluate(
            0,
            [104_857_601]);

        result.Allowed.ShouldBeFalse();
    }

    [Fact]
    public void Create_RejectsNonPositiveLimits()
    {
        Should.Throw<Exception>(() => StorageQuotaConfiguration.Create(
            Guid.NewGuid(),
            null,
            0,
            1));
    }
}

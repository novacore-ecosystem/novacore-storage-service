namespace NovaCore.Storage.UnitTests.Domain.Usage;

public class StorageQuotaLimitsTests
{
    [Fact]
    public void Create_FileLargerThanQuota_Throws()
    {
        Should.Throw<Exception>(() => StorageQuotaConfiguration.Create(
            Guid.NewGuid(),
            null,
            1_000,
            2_000));
    }

    [Fact]
    public void ChangeLimits_FileLargerThanQuota_KeepsTheOldLimits()
    {
        var quota = StorageQuotaConfiguration.Create(
            Guid.NewGuid(),
            null,
            1_000,
            100);

        Should.Throw<Exception>(() => quota.ChangeLimits(500, 600));

        quota.QuotaBytes.ShouldBe(1_000);
        quota.MaxFileSizeBytes.ShouldBe(100);
    }
}

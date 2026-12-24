using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Persistence.Engine;

namespace NovaCore.Storage.UnitTests.Persistence;

public class TenantFilterTests
{
    private readonly Guid _tenantA = Guid.CreateVersion7();
    private readonly Guid _tenantB = Guid.CreateVersion7();

    private StorageDbContext CreateContext(Guid? tenantId)
    {
        var options = new DbContextOptionsBuilder<StorageDbContext>()
            .UseNpgsql("Host=localhost;Database=none")
            .Options;
        var tenant = Substitute.For<ICurrentTenant>();
        tenant.Id.Returns(tenantId);

        return new StorageDbContext(options, tenant);
    }

    [Fact]
    public void Every_entity_that_carries_a_tenant_has_the_tenant_filter()
    {
        using var context = CreateContext(_tenantA);

        var tenantOwned = context.Model
            .GetEntityTypes()
            .Where(x => x.FindProperty("TenantId") is not null)
            .ToArray();
        var unfiltered = tenantOwned
            .Where(x => !x.GetDeclaredQueryFilters().Any(f => f.Expression!.ToString().Contains("CurrentTenantId")))
            .Select(x => x.ClrType.Name)
            .ToArray();

        tenantOwned.ShouldNotBeEmpty();
        unfiltered.ShouldBeEmpty();
    }

    [Fact]
    public void A_query_is_bound_to_the_tenant_of_the_request()
    {
        using var context = CreateContext(_tenantA);

        var sql = context.Resources.ToQueryString();

        sql.ShouldContain(_tenantA.ToString());
        sql.ShouldNotContain(_tenantB.ToString());
    }

    [Fact]
    public void Without_a_tenant_a_query_matches_nothing()
    {
        using var context = CreateContext(null);

        var sql = context.StorageObjects.ToQueryString();

        sql.ShouldContain(Guid.Empty.ToString());
    }

    [Fact]
    public void The_explicit_tenant_path_opts_out_of_the_filter()
    {
        using var context = CreateContext(_tenantA);

        var sql = context.QuotaConfigurations
            .IgnoreQueryFilters()
            .ToQueryString();

        sql.ShouldNotContain(_tenantA.ToString());
    }

    [Fact]
    public void The_tenant_filter_keeps_the_soft_delete_filter()
    {
        using var context = CreateContext(_tenantA);

        var sql = context.Resources.ToQueryString();

        sql.ShouldContain("IsDeleted", Case.Insensitive);
    }
}

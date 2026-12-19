using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.Storage.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools
/// </summary>
public sealed class StorageDbContextFactory : IDesignTimeDbContextFactory<StorageDbContext>
{
    /// <summary>
    /// Creates a context without the application host
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public StorageDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=storage";

        var options = new DbContextOptionsBuilder<StorageDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new StorageDbContext(options);
    }
}

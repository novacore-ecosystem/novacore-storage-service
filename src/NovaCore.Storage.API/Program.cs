using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.Storage.API;
using NovaCore.Storage.Application;
using NovaCore.Storage.Application.Configuration;
using NovaCore.Storage.Infrastructure;
using NovaCore.Storage.Persistence;

using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Personal secret files are added after environment variables and the command line, so they always win; only Vault is read later
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false);

var vault = builder.Configuration
    .GetSection("Vault")
    .Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging(
        "storage-api",
        context.Configuration
            .GetSection("Logging:App")
            .Get<AppLoggingOptions>())
    // Request pipeline, EF commands and HTTP client chatter drown out the service logs
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", LogEventLevel.Warning)
    .WriteToSeq(
        context.Configuration
            .GetSection("Logging:Seq")
            .Get<SeqLoggingOptions>() ?? new()
            {
                Enabled = false,
            }));

// Request bodies may carry one file plus its form fields
var limits = builder.Configuration
    .GetSection(StorageLimitsOptions.SectionName)
    .Get<StorageLimitsOptions>() ?? new();
builder.WebHost.ConfigureKestrel(options =>
    options.Limits.MaxRequestBodySize = limits.DefaultMaxFileSizeBytes + 1024 * 1024);

builder.Services
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "storage-api",
        builder.Configuration
            .GetSection("Tracing")
            .Get<TracingOptions>() ?? new()
            {
                Enabled = false,
            },
        tracing => tracing
            .AddPersistenceTracing());

var app = builder.Build();

// Migrations run separately, before this service starts
app.UseApplication();

app.Run();

/// <summary>
/// Entry point marker for integration tests
/// </summary>
public partial class Program
{
}

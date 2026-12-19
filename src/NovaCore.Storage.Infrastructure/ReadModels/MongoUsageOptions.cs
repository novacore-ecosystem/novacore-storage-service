namespace NovaCore.Storage.Infrastructure.ReadModels;

public sealed class MongoUsageOptions
{
    /// <summary>Configuration section name</summary>
    public const string SectionName = "MongoUsage";

    /// <summary>Whether the usage read model and its worker run; off means no-op</summary>
    public bool Enabled { get; set; }
    /// <summary>MongoDB connection string</summary>
    public string ConnectionString { get; set; } = string.Empty;
    /// <summary>Database holding the summaries</summary>
    public string Database { get; set; } = "nova_storage";
    /// <summary>Seconds between outbox polls</summary>
    public int PollSeconds { get; set; } = 2;
    /// <summary>Most events applied per poll</summary>
    public int BatchSize { get; set; } = 100;
    /// <summary>Failed attempts after which an event is parked</summary>
    public int MaxAttempts { get; set; } = 10;
}

namespace NovaCore.Storage.Infrastructure.StorageProviders.MinIO;

public sealed class MinioOptions
{
    /// <summary>Configuration section name</summary>
    public const string SectionName = "Minio";

    /// <summary>Address the service uses to reach MinIO</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>Address clients reach MinIO on, when it differs from the internal one</summary>
    public string? PublicEndpoint { get; set; }
    /// <summary>Access key of the service account</summary>
    public string AccessKey { get; set; } = string.Empty;
    /// <summary>Secret key of the service account</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Signing region</summary>
    public string Region { get; set; } = "us-east-1";
}

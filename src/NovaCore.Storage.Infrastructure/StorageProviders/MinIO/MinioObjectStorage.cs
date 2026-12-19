using System.Net;

using Amazon.S3;
using Amazon.S3.Model;

using Microsoft.Extensions.Options;

using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Domain.Storage.Enums;

using ByteRange = NovaCore.Storage.Application.Abstractions.Storage.ByteRange;

namespace NovaCore.Storage.Infrastructure.StorageProviders.MinIO;

/// <summary>
/// Object storage over the S3 protocol, served by MinIO
/// </summary>
/// <remarks>
/// Signed URLs are made with a client bound to the public endpoint; they carry no service credentials
/// </remarks>
public sealed class MinioObjectStorage : IObjectStorage, IDisposable
{
    private readonly AmazonS3Client _internal;
    private readonly AmazonS3Client _signer;
    private readonly Protocol _protocol;

    public MinioObjectStorage(IOptions<MinioOptions> options)
    {
        var settings = options.Value;
        var signingEndpoint = string.IsNullOrWhiteSpace(settings.PublicEndpoint)
            ? settings.Endpoint
            : settings.PublicEndpoint;

        _protocol = signingEndpoint.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            ? Protocol.HTTP
            : Protocol.HTTPS;
        _internal = Create(settings, settings.Endpoint);
        _signer = Create(settings, signingEndpoint);
    }

    public StorageProvider Provider => StorageProvider.MinIo;

    public async Task EnsureBucketAsync(
        string bucket,
        CancellationToken ct = default)
    {
        var buckets = await _internal.ListBucketsAsync(ct);
        var exists = buckets.Buckets.Any(x => x.BucketName == bucket);
        if (exists) return;

        await _internal.PutBucketAsync(bucket, ct);
    }

    public async Task<StoredObjectInfo> PutAsync(
        string bucket,
        string key,
        Stream content,
        long size,
        string contentType,
        CancellationToken ct = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
            UseChunkEncoding = false,
        };
        request.Headers.ContentLength = size;

        var response = await _internal.PutObjectAsync(request, ct);

        return new StoredObjectInfo(
            size,
            Unquote(response.ETag),
            response.VersionId);
    }

    public async Task<ObjectContent?> OpenReadAsync(
        string bucket,
        string key,
        ByteRange? range,
        CancellationToken ct = default)
    {
        var request = new GetObjectRequest
        {
            BucketName = bucket,
            Key = key,
        };
        if (range is not null)
            request.ByteRange = new Amazon.S3.Model.ByteRange(range.From, range.To ?? long.MaxValue);

        try
        {
            var response = await _internal.GetObjectAsync(request, ct);
            var total = ParseTotalLength(response, range);

            return new ObjectContent(
                response.ResponseStream,
                response.ContentLength,
                total,
                response.Headers.ContentType);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<StoredObjectInfo?> HeadAsync(
        string bucket,
        string key,
        CancellationToken ct = default)
    {
        try
        {
            var response = await _internal.GetObjectMetadataAsync(bucket, key, ct);

            return new StoredObjectInfo(
                response.ContentLength,
                Unquote(response.ETag),
                response.VersionId);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<StoredObjectInfo> CopyAsync(
        string sourceBucket,
        string sourceKey,
        string targetBucket,
        string targetKey,
        CancellationToken ct = default)
    {
        var response = await _internal.CopyObjectAsync(
            sourceBucket,
            sourceKey,
            targetBucket,
            targetKey,
            ct);
        var info = await HeadAsync(
            targetBucket,
            targetKey,
            ct)
            ?? throw new InvalidOperationException("The copied object is not readable.");

        return info with
        {
            ObjectVersion = response.VersionId,
        };
    }

    public async Task DeleteAsync(
        string bucket,
        string key,
        CancellationToken ct = default)
    {
        await _internal.DeleteObjectAsync(bucket, key, ct);
    }

    public async Task<string> CreateSignedUrlAsync(
        string bucket,
        string key,
        TimeSpan lifetime,
        CancellationToken ct = default)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = bucket,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.Add(lifetime),
            Protocol = _protocol,
        };

        return await _signer.GetPreSignedURLAsync(request);
    }

    public void Dispose()
    {
        _internal.Dispose();
        _signer.Dispose();
    }

    private static long ParseTotalLength(
        GetObjectResponse response,
        ByteRange? range)
    {
        if (range is null) return response.ContentLength;

        // Content-Range: bytes 0-99/1234
        var contentRange = response.ContentRange;
        var slash = contentRange?.LastIndexOf('/') ?? -1;
        var hasTotal = slash >= 0 && long.TryParse(contentRange![(slash + 1)..], out _);

        return hasTotal
            ? long.Parse(contentRange![(slash + 1)..])
            : response.ContentLength;
    }

    private static string? Unquote(string? etag) => etag?.Trim('"');

    private static AmazonS3Client Create(
        MinioOptions settings,
        string endpoint)
    {
        var config = new AmazonS3Config
        {
            ServiceURL = endpoint,
            ForcePathStyle = true,
            AuthenticationRegion = settings.Region,
        };

        return new AmazonS3Client(
            settings.AccessKey,
            settings.SecretKey,
            config);
    }
}

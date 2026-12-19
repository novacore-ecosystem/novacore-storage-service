using System.Net.Http.Headers;
using System.Net.Mime;

using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

namespace NovaCore.Storage.API.Endpoints.Common;

/// <summary>
/// Turns opened content into a streamed response with HTTP Range support
/// </summary>
internal static class ContentResponses
{
    /// <summary>
    /// Reads a single byte range from the request; suffix and multiple ranges are ignored
    /// </summary>
    /// <param name="request">HTTP request</param>
    /// <returns>The range, or null for the whole content</returns>
    public static ByteRange? ParseRange(HttpRequest request)
    {
        var header = request.Headers.Range.ToString();
        if (!RangeHeaderValue.TryParse(header, out var parsed)) return null;
        if (parsed.Unit != "bytes" || parsed.Ranges.Count != 1) return null;

        var range = parsed.Ranges.First();
        if (range.From is not { } from) return null;

        return new ByteRange(from, range.To);
    }

    /// <summary>
    /// Writes the content as a stream, with 206 when a range was served
    /// </summary>
    /// <param name="context">HTTP context</param>
    /// <param name="result">Opened content</param>
    /// <param name="range">Range that was asked for</param>
    /// <param name="asDownload">Whether the browser should save instead of show</param>
    /// <returns>The response</returns>
    public static IResult Stream(
        HttpContext context,
        OpenResourceContentResult result,
        ByteRange? range,
        bool asDownload)
    {
        var response = context.Response;
        var content = result.Content;

        response.Headers.AcceptRanges = "bytes";
        response.Headers.CacheControl = "private, max-age=0";

        var disposition = new ContentDisposition
        {
            FileName = result.FileName,
            Inline = !asDownload,
        };
        response.Headers.ContentDisposition = disposition.ToString();

        if (range is not null)
        {
            var last = range.From + content.Length - 1;
            response.StatusCode = StatusCodes.Status206PartialContent;
            response.Headers.ContentRange = $"bytes {range.From}-{last}/{content.TotalLength}";
        }

        return Results.Stream(
            content.Stream,
            content.ContentType);
    }
}

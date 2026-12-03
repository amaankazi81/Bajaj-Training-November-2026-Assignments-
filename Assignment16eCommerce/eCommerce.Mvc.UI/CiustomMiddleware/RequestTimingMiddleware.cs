using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.CiustomMiddleware;

public class RequestTimingMiddleware(
    RequestDelegate next,
    ILogger<RequestTimingMiddleware> logger,
    IHttpClientFactory httpClientFactory,
    IMemoryCache memoryCache)
{
    private static readonly ConcurrentDictionary<string, long> LocationRequestCounts = new();

    public async Task InvokeAsync(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress;
        var ip = ipAddress?.ToString() ?? "Unknown";
        var location = ipAddress == null || !IsPublicAddress(ipAddress)
            ? new GeoLocation("Local/Private", "Unknown", true)
            : await GetLocationAsync(ip, context.RequestAborted);
        var locationName = $"{location.City}, {location.Country}";
        var requestCount = LocationRequestCounts.AddOrUpdate(locationName, 1, (_, count) => count + 1);
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation(
                "Request {Method} {Path} from IP {IpAddress}, approximate location {Location} (requests from this location: {RequestCount}) returned {StatusCode} in {ElapsedMs} ms",
                context.Request.Method,
                context.Request.Path,
                ip,
                locationName,
                requestCount,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    private async Task<GeoLocation> GetLocationAsync(string ip, CancellationToken cancellationToken)
    {
        return await memoryCache.GetOrCreateAsync($"GeoLocation:{ip}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(3));

            try
            {
                var result = await httpClientFactory.CreateClient()
                    .GetFromJsonAsync<GeoLocationResponse>(
                        $"https://ipapi.co/{ip}/json/", timeout.Token);
                if (result == null || result.Error)
                {
                    logger.LogWarning("Geolocation lookup returned no result for IP {IpAddress}.", ip);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                    return new GeoLocation("Unknown", "Unknown", false);
                }

                return new GeoLocation(
                    string.IsNullOrWhiteSpace(result.City) ? "Unknown" : result.City,
                    string.IsNullOrWhiteSpace(result.CountryName) ? "Unknown" : result.CountryName,
                    true);
            }
            catch (HttpRequestException exception)
            {
                logger.LogWarning(exception, "Geolocation lookup failed for IP {IpAddress}.", ip);
            }
            catch (System.Text.Json.JsonException exception)
            {
                logger.LogWarning(exception, "Geolocation response was invalid for IP {IpAddress}.", ip);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning("Geolocation lookup timed out for IP {IpAddress}.", ip);
            }

            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return new GeoLocation("Unknown", "Unknown", false);
        }) ?? new GeoLocation("Unknown", "Unknown", false);
    }

    private static bool IsPublicAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address))
        {
            return false;
        }

        var bytes = address.GetAddressBytes();
        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            return bytes[0] != 0 && bytes[0] != 10 && bytes[0] != 127 && bytes[0] < 224 &&
                   !(bytes[0] == 169 && bytes[1] == 254) &&
                   !(bytes[0] == 172 && bytes[1] is >= 16 and <= 31) &&
                   !(bytes[0] == 192 && bytes[1] == 168) &&
                   !(bytes[0] == 100 && bytes[1] is >= 64 and <= 127);
        }

        return address.AddressFamily == AddressFamily.InterNetworkV6 &&
               !address.IsIPv6LinkLocal && !address.IsIPv6SiteLocal && !address.IsIPv6Multicast &&
               (bytes[0] & 0xFE) != 0xFC;
    }

    private sealed record GeoLocation(string City, string Country, bool LookupSucceeded);

    private sealed class GeoLocationResponse
    {
        public string? City { get; set; }

        [JsonPropertyName("country_name")]
        public string? CountryName { get; set; }

        public bool Error { get; set; }
    }
}

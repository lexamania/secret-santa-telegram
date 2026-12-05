using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

using SecretSanta.TelegramApi.Attributes;
using SecretSanta.Shared.Configurations;
using SecretSanta.TelegramApi.Models;
using System.Diagnostics.CodeAnalysis;

namespace SecretSanta.TelegramApi.Services;

[RequiredService(InjectionType.Singleton)]
public sealed class TelegramInitDataValidator(IOptions<TelegramBotOptions> options)
{
    private static readonly TimeSpan MaxAge = TimeSpan.FromHours(24);

    public bool TryValidate(
        string? initData,
        [NotNullWhen(true)] out TelegramInitData? validatedData,
        out string? failureReason)
    {
        validatedData = null;
        failureReason = null;

        if (string.IsNullOrWhiteSpace(initData))
        {
            return Fail("missing", out failureReason);
        }

        var parameters = QueryHelpers.ParseQuery(initData);
        if (parameters.Any(parameter => parameter.Value.Count != 1))
        {
            return Fail("duplicate_parameter", out failureReason);
        }

        if (!TryGetSingleValue(parameters, "hash", out var receivedHash)
            || receivedHash.Length != 64)
        {
            return Fail("missing_or_invalid_hash", out failureReason);
        }

        if (!TryGetSingleValue(parameters, "auth_date", out var authDateValue)
            || !long.TryParse(authDateValue, NumberStyles.None, CultureInfo.InvariantCulture, out var authDate))
        {
            return Fail("missing_or_invalid_auth_date", out failureReason);
        }

        if (!TryGetSingleValue(parameters, "user", out var userJson))
        {
            return Fail("missing_user", out failureReason);
        }

        byte[] receivedHashBytes;
        try
        {
            receivedHashBytes = Convert.FromHexString(receivedHash);
        }
        catch (FormatException)
        {
            return Fail("invalid_hash_encoding", out failureReason);
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var maxAgeSeconds = (long)MaxAge.TotalSeconds;
        if (authDate > now + 60)
        {
            return Fail("auth_date_in_future", out failureReason);
        }

        if (now - authDate > maxAgeSeconds)
        {
            return Fail("auth_date_expired", out failureReason);
        }

        var dataCheckString = string.Join(
            '\n',
            parameters
                .Where(parameter => parameter.Key is not ("hash" or "signature"))
                .OrderBy(parameter => parameter.Key, StringComparer.Ordinal)
                .Select(parameter => $"{parameter.Key}={parameter.Value}"));

        var secretKey = HMACSHA256.HashData(
            Encoding.UTF8.GetBytes("WebAppData"),
            Encoding.UTF8.GetBytes(options.Value.Token));
        var expectedHash = HMACSHA256.HashData(
            secretKey,
            Encoding.UTF8.GetBytes(dataCheckString));

        if (!CryptographicOperations.FixedTimeEquals(receivedHashBytes, expectedHash))
        {
            return Fail("hash_mismatch", out failureReason);
        }

        try
        {
            var user = JsonSerializer.Deserialize<TelegramUser>(userJson);
            if (user is null || user.Id <= 0 || string.IsNullOrWhiteSpace(user.FirstName))
            {
                return Fail("invalid_user", out failureReason);
            }

            DateTimeOffset authDateTime;
            try
            {
                authDateTime = DateTimeOffset.FromUnixTimeSeconds(authDate);
            }
            catch (ArgumentOutOfRangeException)
            {
                return Fail("auth_date_out_of_range", out failureReason);
            }

            validatedData = new TelegramInitData(
                user,
                authDateTime,
                GetOptionalValue(parameters, "query_id"),
                GetOptionalValue(parameters, "start_param"),
                GetOptionalValue(parameters, "chat_type"),
                GetOptionalValue(parameters, "chat_instance"));
            return true;
        }
        catch (JsonException)
        {
            return Fail("invalid_user_json", out failureReason);
        }
    }

    private static bool Fail(string reason, out string? failureReason)
    {
        failureReason = reason;
        return false;
    }

    private static bool TryGetSingleValue(
        IDictionary<string, StringValues> parameters,
        string key,
        out string value)
    {
        value = string.Empty;
        if (!parameters.TryGetValue(key, out var values) || values.Count != 1)
        {
            return false;
        }

        value = values[0] ?? string.Empty;
        return value.Length > 0;
    }

    private static string? GetOptionalValue(
        IDictionary<string, StringValues> parameters,
        string key)
        => parameters.TryGetValue(key, out var values) && values.Count == 1
            ? values[0]
            : null;
}

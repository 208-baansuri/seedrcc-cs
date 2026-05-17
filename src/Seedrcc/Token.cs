using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Seedrcc;

/// <summary>
/// Represents Seedr authentication credentials.
/// </summary>
public sealed record Token
{
    /// <summary>
    /// Gets the current access token.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; }

    /// <summary>
    /// Gets the refresh token used to renew the access token.
    /// </summary>
    [JsonPropertyName("refresh_token")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RefreshToken { get; init; }

    /// <summary>
    /// Gets the device code used for device authorization flows.
    /// </summary>
    [JsonPropertyName("device_code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeviceCode { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Token"/> record.
    /// </summary>
    /// <param name="accessToken">Access token value.</param>
    /// <param name="refreshToken">Refresh token value.</param>
    /// <param name="deviceCode">Device code value.</param>
    [JsonConstructor]
    public Token(string accessToken, string? refreshToken = null, string? deviceCode = null)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        DeviceCode = deviceCode;
    }

    /// <summary>
    /// Converts this token to a dictionary keyed by API field names.
    /// </summary>
    /// <returns>Dictionary containing token fields.</returns>
    public Dictionary<string, object> ToDictionary()
    {
        var values = new Dictionary<string, object>
        {
            ["access_token"] = AccessToken,
        };

        if (RefreshToken is not null)
        {
            values["refresh_token"] = RefreshToken;
        }

        if (DeviceCode is not null)
        {
            values["device_code"] = DeviceCode;
        }

        return values;
    }

    /// <summary>
    /// Serializes this token as JSON.
    /// </summary>
    /// <returns>JSON representation of the token.</returns>
    public string ToJson() => JsonSerializer.Serialize(ToDictionary());

    /// <summary>
    /// Serializes this token as Base64-encoded JSON.
    /// </summary>
    /// <returns>Base64 token string.</returns>
    public string ToBase64() => Convert.ToBase64String(Encoding.UTF8.GetBytes(ToJson()));

    /// <summary>
    /// Returns the JSON representation of this token.
    /// </summary>
    /// <returns>JSON representation of the token.</returns>
    public override string ToString() => ToJson();

    /// <summary>
    /// Returns a masked, log-safe token string.
    /// </summary>
    /// <returns>Masked token representation.</returns>
    public string ToMaskedString()
    {
        static string Mask(string? value) => value is null ? "None" : $"{value[..Math.Min(5, value.Length)]}****";

        return $"Token(access_token={Mask(AccessToken)}, refresh_token={Mask(RefreshToken)}, device_code={Mask(DeviceCode)})";
    }

    /// <summary>
    /// Creates a token from dictionary data.
    /// </summary>
    /// <param name="data">Dictionary containing token fields.</param>
    /// <returns>Parsed token instance.</returns>
    /// <exception cref="TokenException">Thrown when required fields are missing or invalid.</exception>
    public static Token FromDictionary(IDictionary<string, object?> data)
    {
        if (!data.TryGetValue("access_token", out var accessTokenValue) || accessTokenValue is not string accessToken)
        {
            throw new TokenException("Failed to create Token from dictionary: missing access_token.");
        }

        return new Token(
            accessToken,
            data.TryGetValue("refresh_token", out var refreshTokenValue) ? refreshTokenValue as string : null,
            data.TryGetValue("device_code", out var deviceCodeValue) ? deviceCodeValue as string : null);
    }

    /// <summary>
    /// Creates a token from a JSON payload.
    /// </summary>
    /// <param name="json">JSON token payload.</param>
    /// <returns>Parsed token instance.</returns>
    /// <exception cref="TokenException">Thrown when parsing fails.</exception>
    public static Token FromJson(string json)
    {
        try
        {
            var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)
                ?? throw new TokenException("Failed to decode JSON: empty token payload.");

            var normalized = new Dictionary<string, object?>();
            foreach (var pair in data)
            {
                normalized[pair.Key] = pair.Value.ValueKind switch
                {
                    JsonValueKind.String => pair.Value.GetString(),
                    JsonValueKind.Number when pair.Value.TryGetInt64(out var integerValue) => integerValue,
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    JsonValueKind.Null => null,
                    _ => pair.Value.ToString(),
                };
            }

            return FromDictionary(normalized);
        }
        catch (JsonException ex)
        {
            throw new TokenException($"Failed to decode JSON: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates a token from a Base64-encoded JSON payload.
    /// </summary>
    /// <param name="base64">Base64 token payload.</param>
    /// <returns>Parsed token instance.</returns>
    /// <exception cref="TokenException">Thrown when decoding or parsing fails.</exception>
    public static Token FromBase64(string base64)
    {
        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            return FromJson(json);
        }
        catch (FormatException ex)
        {
            throw new TokenException($"Failed to decode Base64 string: {ex.Message}");
        }
    }
}
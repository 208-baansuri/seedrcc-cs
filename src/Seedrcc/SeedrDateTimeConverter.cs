using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Seedrcc;

/// <summary>
/// Converts Seedr date/time fields between API formats and <see cref="DateTime"/> values.
/// </summary>
public sealed class SeedrDateTimeConverter : JsonConverter<DateTime?>
{
    /// <summary>
    /// Reads a nullable <see cref="DateTime"/> from Seedr JSON date formats.
    /// </summary>
    /// <param name="reader">JSON reader.</param>
    /// <param name="typeToConvert">Target type.</param>
    /// <param name="options">Serializer options.</param>
    /// <returns>Parsed date/time value, or <see langword="null"/>.</returns>
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.Number when reader.TryGetInt64(out var unixSeconds) => DateTimeOffset.FromUnixTimeSeconds(unixSeconds).LocalDateTime,
            JsonTokenType.String when DateTime.TryParseExact(reader.GetString(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) => parsed,
            JsonTokenType.String when long.TryParse(reader.GetString(), out var parsedUnixSeconds) => DateTimeOffset.FromUnixTimeSeconds(parsedUnixSeconds).LocalDateTime,
            _ => null,
        };
    }

    /// <summary>
    /// Writes a nullable <see cref="DateTime"/> in Seedr's string date format.
    /// </summary>
    /// <param name="writer">JSON writer.</param>
    /// <param name="value">Date/time value.</param>
    /// <param name="options">Serializer options.</param>
    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
    }
}
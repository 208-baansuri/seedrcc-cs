using System.Text.Json;
using System.Text.Json.Serialization;

namespace Seedrcc;

/// <summary>
/// Converts arrays of Seedr date/time values to nullable <see cref="DateTime"/> lists.
/// </summary>
public sealed class SeedrDateTimeListConverter : JsonConverter<List<DateTime?>>
{
    /// <summary>
    /// Reads a list of nullable <see cref="DateTime"/> values from JSON.
    /// </summary>
    /// <param name="reader">JSON reader.</param>
    /// <param name="typeToConvert">Target type.</param>
    /// <param name="options">Serializer options.</param>
    /// <returns>Parsed list of date/time values.</returns>
    public override List<DateTime?> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return [];
        }

        if (reader.TokenType != JsonTokenType.StartArray)
        {
            return [];
        }

        var values = new List<DateTime?>();
        var dateTimeConverter = new SeedrDateTimeConverter();
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
            {
                break;
            }

            var element = dateTimeConverter.Read(ref reader, typeof(DateTime?), options);
            values.Add(element);
        }

        return values;
    }

    /// <summary>
    /// Writes a list of nullable <see cref="DateTime"/> values to JSON.
    /// </summary>
    /// <param name="writer">JSON writer.</param>
    /// <param name="value">List of date/time values.</param>
    /// <param name="options">Serializer options.</param>
    public override void Write(Utf8JsonWriter writer, List<DateTime?> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var item in value)
        {
            if (item is null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(item.Value.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        writer.WriteEndArray();
    }
}
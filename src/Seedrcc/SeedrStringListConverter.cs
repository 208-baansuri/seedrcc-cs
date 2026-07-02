using System.Text.Json;
using System.Text.Json.Serialization;

namespace Seedrcc;

/// <summary>
/// Converts a JSON string or array of strings into a list of strings.
/// </summary>
public sealed class SeedrStringListConverter : JsonConverter<List<string>?>
{
    /// <summary>
    /// Reads either a single string or an array of strings.
    /// </summary>
    /// <param name="reader">JSON reader.</param>
    /// <param name="typeToConvert">Target type.</param>
    /// <param name="options">Serializer options.</param>
    /// <returns>A list of strings, or <see langword="null" />.</returns>
    public override List<string>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.String => [reader.GetString() ?? string.Empty],
            JsonTokenType.StartArray => ReadArray(ref reader),
            _ => null,
        };
    }

    /// <summary>
    /// Writes the list as a JSON array.
    /// </summary>
    /// <param name="writer">JSON writer.</param>
    /// <param name="value">List of strings.</param>
    /// <param name="options">Serializer options.</param>
    public override void Write(Utf8JsonWriter writer, List<string>? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStartArray();
        foreach (var item in value)
        {
            writer.WriteStringValue(item);
        }
        writer.WriteEndArray();
    }

    private static List<string> ReadArray(ref Utf8JsonReader reader)
    {
        var values = new List<string>();

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
            {
                break;
            }

            values.Add(reader.TokenType == JsonTokenType.String ? reader.GetString() ?? string.Empty : JsonSerializer.Deserialize<string>(ref reader) ?? string.Empty);
        }

        return values;
    }
}

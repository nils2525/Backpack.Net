using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Backpack.Net.Converters;

/// <summary>Converts matching-engine microseconds without losing sub-millisecond precision.</summary>
public sealed class MicrosecondTimestampConverter : JsonConverter<DateTime>
{
    /// <inheritdoc />
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.TokenType == JsonTokenType.String ? long.Parse(reader.GetString()!, CultureInfo.InvariantCulture) : reader.GetInt64();
        return DateTime.UnixEpoch.AddTicks(checked(value * 10));
    }
    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) => writer.WriteNumberValue((value.ToUniversalTime() - DateTime.UnixEpoch).Ticks / 10);
}

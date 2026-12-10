using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace pnyx.net.util.dates;

public class UtcDateJsonConverter : JsonConverter<UtcDate>
{
    public override UtcDate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("Expected a UTC timestamp string.");

        return new UtcDate(reader.GetDateTime());
    }

    public override void Write(Utf8JsonWriter writer, UtcDate value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.utc);
    }
}
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fartak.API.Framework
{
    // شناسه‌های اسنوفلِیک (64بیتی) در JSON به‌صورت رشته — JS فقط تا 2^53-1 دقت دارد
    public sealed class LongToStringJsonConverter : JsonConverter<long>
    {
        public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
                return long.TryParse(reader.GetString(), out var value)
                    ? value
                    : throw new JsonException($"'{reader.GetString()}' عدد معتبری نیست.");

            return reader.GetInt64();
        }

        public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.ToString());
    }
}
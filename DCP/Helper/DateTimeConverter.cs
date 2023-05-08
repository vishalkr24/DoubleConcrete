using System.Text.Json;
using System.Text.Json.Serialization;

namespace DCP.Helper
{
    public class DateTimeConverter : JsonConverter<DateTime>
    {
        private readonly string _format;

        public DateTimeConverter(string format)
        {
            _format = format;
        }

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {

            if (reader.GetString() != "Invalid date")
            {
                return DateTime.Parse(reader.GetString());
            }
            return DateTime.Parse(DateTime.Now.ToString());

        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(_format));
        }

    }
}

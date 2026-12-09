#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class CreateTelemetryExportConfigRequestV1ExportTypeJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.CreateTelemetryExportConfigRequestV1ExportType>
    {
        /// <inheritdoc />
        public override global::Baseten.CreateTelemetryExportConfigRequestV1ExportType Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Baseten.CreateTelemetryExportConfigRequestV1ExportTypeExtensions.ToEnum(stringValue) ?? throw new global::System.Text.Json.JsonException($"Unknown value '{stringValue}' for global::Baseten.CreateTelemetryExportConfigRequestV1ExportType.");
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.CreateTelemetryExportConfigRequestV1ExportType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.CreateTelemetryExportConfigRequestV1ExportType);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.CreateTelemetryExportConfigRequestV1ExportType value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::Baseten.CreateTelemetryExportConfigRequestV1ExportTypeExtensions.ToValueString(value));
        }
    }
}

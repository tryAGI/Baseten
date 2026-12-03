#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class AuditLogEventTelemetryExportUpdatedV1ExportTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType?>
    {
        /// <inheritdoc />
        public override global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType? Read(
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
                        return global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Baseten.AuditLogEventTelemetryExportUpdatedV1ExportTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}

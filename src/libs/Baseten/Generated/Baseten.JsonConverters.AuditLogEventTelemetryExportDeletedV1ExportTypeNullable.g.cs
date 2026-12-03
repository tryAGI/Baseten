#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class AuditLogEventTelemetryExportDeletedV1ExportTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType?>
    {
        /// <inheritdoc />
        public override global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType? Read(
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
                        return global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Baseten.AuditLogEventTelemetryExportDeletedV1ExportTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}

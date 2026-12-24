#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class AuditLogLoopsScopeV1NullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.AuditLogLoopsScopeV1?>
    {
        /// <inheritdoc />
        public override global::Baseten.AuditLogLoopsScopeV1? Read(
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
                        return global::Baseten.AuditLogLoopsScopeV1Extensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.AuditLogLoopsScopeV1)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.AuditLogLoopsScopeV1?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.AuditLogLoopsScopeV1? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Baseten.AuditLogLoopsScopeV1Extensions.ToValueString(value.Value));
            }
        }
    }
}

#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class TrainingBDNMountResponseV1UpdatePolicyNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.TrainingBDNMountResponseV1UpdatePolicy?>
    {
        /// <inheritdoc />
        public override global::Baseten.TrainingBDNMountResponseV1UpdatePolicy? Read(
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
                        return global::Baseten.TrainingBDNMountResponseV1UpdatePolicyExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.TrainingBDNMountResponseV1UpdatePolicy)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.TrainingBDNMountResponseV1UpdatePolicy?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.TrainingBDNMountResponseV1UpdatePolicy? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Baseten.TrainingBDNMountResponseV1UpdatePolicyExtensions.ToValueString(value.Value));
            }
        }
    }
}

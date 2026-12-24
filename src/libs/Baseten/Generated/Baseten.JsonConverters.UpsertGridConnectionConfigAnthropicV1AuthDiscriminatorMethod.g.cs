#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethodJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod>
    {
        /// <inheritdoc />
        public override global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod Read(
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
                        return global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethodExtensions.ToEnum(stringValue) ?? throw new global::System.Text.Json.JsonException($"Unknown value '{stringValue}' for global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod.");
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethodExtensions.ToValueString(value));
        }
    }
}

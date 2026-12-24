#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethodNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod?>
    {
        /// <inheritdoc />
        public override global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod? Read(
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
                        return global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethodExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethodExtensions.ToValueString(value.Value));
            }
        }
    }
}

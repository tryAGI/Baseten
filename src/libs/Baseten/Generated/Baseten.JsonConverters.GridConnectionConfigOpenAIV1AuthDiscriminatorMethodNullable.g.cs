#nullable enable

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public sealed class GridConnectionConfigOpenAIV1AuthDiscriminatorMethodNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod?>
    {
        /// <inheritdoc />
        public override global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? Read(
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
                        return global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethodExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethodExtensions.ToValueString(value.Value));
            }
        }
    }
}

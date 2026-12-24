#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public class Auth3JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.Auth3>
    {
        /// <inheritdoc />
        public override global::Baseten.Auth3 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Baseten.GridConnectionApiKeyAuthV1? apiKey = default;
            if (discriminator?.Method == global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod.ApiKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridConnectionApiKeyAuthV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridConnectionApiKeyAuthV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.GridConnectionApiKeyAuthV1)}");
                apiKey = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.GridConnectionAnthropicOidcAuthV1? oidc = default;
            if (discriminator?.Method == global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod.Oidc)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridConnectionAnthropicOidcAuthV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridConnectionAnthropicOidcAuthV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.GridConnectionAnthropicOidcAuthV1)}");
                oidc = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Baseten.Auth3(
                discriminator?.Method,
                apiKey,

                oidc
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.Auth3 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsApiKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridConnectionApiKeyAuthV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridConnectionApiKeyAuthV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.GridConnectionApiKeyAuthV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickApiKey(), typeInfo);
            }
            else if (value.IsOidc)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridConnectionAnthropicOidcAuthV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridConnectionAnthropicOidcAuthV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.GridConnectionAnthropicOidcAuthV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOidc(), typeInfo);
            }
        }
    }
}
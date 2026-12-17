#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public class ConditionsItemJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.ConditionsItem>
    {
        /// <inheritdoc />
        public override global::Baseten.ConditionsItem Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? upstreamError = default;
            if (discriminator?.Type == global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType.UpstreamError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridRouteUpstreamErrorFallbackConditionV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1)}");
                upstreamError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Baseten.ConditionsItem(
                discriminator?.Type,
                upstreamError
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.ConditionsItem value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsUpstreamError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.GridRouteUpstreamErrorFallbackConditionV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUpstreamError(), typeInfo);
            }
        }
    }
}
#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public class ConditionsItem2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.ConditionsItem2>
    {
        /// <inheritdoc />
        public override global::Baseten.ConditionsItem2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? upstreamError = default;
            if (discriminator?.Type == global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType.UpstreamError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1)}");
                upstreamError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Baseten.ConditionsItem2(
                discriminator?.Type,
                upstreamError
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.ConditionsItem2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsUpstreamError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUpstreamError(), typeInfo);
            }
        }
    }
}
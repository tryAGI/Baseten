#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Baseten.JsonConverters
{
    /// <inheritdoc />
    public class EventDataJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Baseten.EventData>
    {
        /// <inheritdoc />
        public override global::Baseten.EventData Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEntryV1EventDataDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEntryV1EventDataDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEntryV1EventDataDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Baseten.AuditLogEventModelDeployedV1? modelDeployed = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeployedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeployedV1)}");
                modelDeployed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentActivatedV1? modelDeploymentActivated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentActivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentActivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentActivatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentActivatedV1)}");
                modelDeploymentActivated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? modelDeploymentDeactivated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentDeactivatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1)}");
                modelDeploymentDeactivated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentRetriedV1? modelDeploymentRetried = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentRetried)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentRetriedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentRetriedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentRetriedV1)}");
                modelDeploymentRetried = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentPromotedV1? modelDeploymentPromoted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentPromoted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentPromotedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentPromotedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentPromotedV1)}");
                modelDeploymentPromoted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? modelDeploymentAutoscalingSettingsChanged = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentAutoscalingSettingsChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1)}");
                modelDeploymentAutoscalingSettingsChanged = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? modelDeploymentRequestBackpressureSettingsChanged = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentRequestBackpressureSettingsChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1)}");
                modelDeploymentRequestBackpressureSettingsChanged = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? modelDeploymentInstanceTypeChanged = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentInstanceTypeChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1)}");
                modelDeploymentInstanceTypeChanged = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeploymentDeletedV1? modelDeploymentDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeploymentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeploymentDeletedV1)}");
                modelDeploymentDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelDeletedV1? modelDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelDeletedV1)}");
                modelDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelRenamedV1? modelRenamed = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelRenamed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelRenamedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelRenamedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelRenamedV1)}");
                modelRenamed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainDeployedV1? chainDeployed = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeployedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainDeployedV1)}");
                chainDeployed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainDeploymentActivatedV1? chainDeploymentActivated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentActivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentActivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentActivatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainDeploymentActivatedV1)}");
                chainDeploymentActivated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? chainDeploymentDeactivated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentDeactivatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1)}");
                chainDeploymentDeactivated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainDeploymentPromotedV1? chainDeploymentPromoted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentPromoted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentPromotedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentPromotedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainDeploymentPromotedV1)}");
                chainDeploymentPromoted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? chainletAutoscalingSettingsChanged = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainletAutoscalingSettingsChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1)}");
                chainletAutoscalingSettingsChanged = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? chainletInstanceTypeChanged = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainletInstanceTypeChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainletInstanceTypeChangedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1)}");
                chainletInstanceTypeChanged = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainDeploymentDeletedV1? chainDeploymentDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeploymentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainDeploymentDeletedV1)}");
                chainDeploymentDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainDeletedV1? chainDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainDeletedV1)}");
                chainDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainEnvironmentCreatedV1? chainEnvironmentCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainEnvironmentCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainEnvironmentCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainEnvironmentCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainEnvironmentCreatedV1)}");
                chainEnvironmentCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? chainEnvironmentUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ChainEnvironmentUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainEnvironmentUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1)}");
                chainEnvironmentUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventSecretUpdatedV1? secretUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.SecretUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventSecretUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventSecretUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventSecretUpdatedV1)}");
                secretUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventSecretDeletedV1? secretDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.SecretDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventSecretDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventSecretDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventSecretDeletedV1)}");
                secretDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventApiKeyCreatedV1? apiKeyCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventApiKeyCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventApiKeyCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventApiKeyCreatedV1)}");
                apiKeyCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventApiKeyDeletedV1? apiKeyDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventApiKeyDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventApiKeyDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventApiKeyDeletedV1)}");
                apiKeyDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? apiKeyLifetimeLimitsUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ApiKeyLifetimeLimitsUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1)}");
                apiKeyLifetimeLimitsUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? organizationApiKeySettingsUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationApiKeySettingsUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1)}");
                organizationApiKeySettingsUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? organizationIpAllowlistUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationIpAllowlistUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1)}");
                organizationIpAllowlistUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? teamIpAllowlistUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TeamIpAllowlistUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1)}");
                teamIpAllowlistUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGatewayEndpointCreatedV1? gatewayEndpointCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGatewayEndpointCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGatewayEndpointCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGatewayEndpointCreatedV1)}");
                gatewayEndpointCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? gatewayEndpointUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGatewayEndpointUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1)}");
                gatewayEndpointUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGatewayEndpointDeletedV1? gatewayEndpointDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GatewayEndpointDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGatewayEndpointDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGatewayEndpointDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGatewayEndpointDeletedV1)}");
                gatewayEndpointDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventProviderConnectionCreatedV1? providerConnectionCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventProviderConnectionCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventProviderConnectionCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventProviderConnectionCreatedV1)}");
                providerConnectionCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventProviderConnectionUpdatedV1? providerConnectionUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventProviderConnectionUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventProviderConnectionUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventProviderConnectionUpdatedV1)}");
                providerConnectionUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventProviderConnectionDeletedV1? providerConnectionDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ProviderConnectionDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventProviderConnectionDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventProviderConnectionDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventProviderConnectionDeletedV1)}");
                providerConnectionDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGridMachineUserCreatedV1? gridMachineUserCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridMachineUserCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridMachineUserCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGridMachineUserCreatedV1)}");
                gridMachineUserCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGridMachineUserUpdatedV1? gridMachineUserUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridMachineUserUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridMachineUserUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGridMachineUserUpdatedV1)}");
                gridMachineUserUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGridMachineUserDeletedV1? gridMachineUserDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GridMachineUserDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridMachineUserDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridMachineUserDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGridMachineUserDeletedV1)}");
                gridMachineUserDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGridGuardrailCreatedV1? gridGuardrailCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridGuardrailCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridGuardrailCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGridGuardrailCreatedV1)}");
                gridGuardrailCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGridGuardrailUpdatedV1? gridGuardrailUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridGuardrailUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridGuardrailUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGridGuardrailUpdatedV1)}");
                gridGuardrailUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventGridGuardrailDeletedV1? gridGuardrailDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.GridGuardrailDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridGuardrailDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridGuardrailDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventGridGuardrailDeletedV1)}");
                gridGuardrailDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventUserInvitedV1? userInvited = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.UserInvited)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserInvitedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserInvitedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventUserInvitedV1)}");
                userInvited = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventUserJoinedOrganizationV1? userJoinedOrganization = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.UserJoinedOrganization)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserJoinedOrganizationV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserJoinedOrganizationV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventUserJoinedOrganizationV1)}");
                userJoinedOrganization = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? webhookSigningSecretCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1)}");
                webhookSigningSecretCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? webhookSigningSecretRotated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretRotated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1)}");
                webhookSigningSecretRotated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? webhookSigningSecretDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.WebhookSigningSecretDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1)}");
                webhookSigningSecretDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventUserRoleUpdatedV1? userRoleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.UserRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserRoleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventUserRoleUpdatedV1)}");
                userRoleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? userTeamRoleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.UserTeamRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserTeamRoleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1)}");
                userTeamRoleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventUserRemovedFromTeamV1? userRemovedFromTeam = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.UserRemovedFromTeam)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserRemovedFromTeamV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserRemovedFromTeamV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventUserRemovedFromTeamV1)}");
                userRemovedFromTeam = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventUserRemovedV1? userRemoved = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.UserRemoved)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserRemovedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserRemovedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventUserRemovedV1)}");
                userRemoved = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? invitedUserRoleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1)}");
                invitedUserRoleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? invitedUserTeamRoleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserTeamRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1)}");
                invitedUserTeamRoleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? invitedUserRemovedFromTeam = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRemovedFromTeam)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1)}");
                invitedUserRemovedFromTeam = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventInvitedUserRemovedV1? invitedUserRemoved = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.InvitedUserRemoved)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserRemovedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserRemovedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventInvitedUserRemovedV1)}");
                invitedUserRemoved = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTeamCreatedV1? teamCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TeamCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTeamCreatedV1)}");
                teamCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTeamUpdatedV1? teamUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TeamUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTeamUpdatedV1)}");
                teamUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTeamDeletedV1? teamDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TeamDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTeamDeletedV1)}");
                teamDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? directoryGroupRoleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.DirectoryGroupRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1)}");
                directoryGroupRoleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? requireGroupBasedAdminsEnabled = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.RequireGroupBasedAdminsEnabled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1)}");
                requireGroupBasedAdminsEnabled = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventEnvironmentCreatedV1? environmentCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventEnvironmentCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventEnvironmentCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventEnvironmentCreatedV1)}");
                environmentCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventEnvironmentUpdatedV1? environmentUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventEnvironmentUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventEnvironmentUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventEnvironmentUpdatedV1)}");
                environmentUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventEnvironmentDeletedV1? environmentDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.EnvironmentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventEnvironmentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventEnvironmentDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventEnvironmentDeletedV1)}");
                environmentDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventReplicaTerminatedV1? replicaTerminated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ReplicaTerminated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventReplicaTerminatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventReplicaTerminatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventReplicaTerminatedV1)}");
                replicaTerminated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventModelPromotionControlActionV1? modelPromotionControlAction = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ModelPromotionControlAction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelPromotionControlActionV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelPromotionControlActionV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventModelPromotionControlActionV1)}");
                modelPromotionControlAction = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventSshCertificateSignedV1? sshCertificateSigned = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.SshCertificateSigned)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventSshCertificateSignedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventSshCertificateSignedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventSshCertificateSignedV1)}");
                sshCertificateSigned = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeDeletedV1? volumeDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeDeletedV1)}");
                volumeDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeVersionDeletedV1? volumeVersionDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeVersionDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeVersionDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeVersionDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeVersionDeletedV1)}");
                volumeVersionDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeVersionRestoredV1? volumeVersionRestored = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeVersionRestored)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeVersionRestoredV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeVersionRestoredV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeVersionRestoredV1)}");
                volumeVersionRestored = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeTagSetV1? volumeTagSet = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeTagSet)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeTagSetV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeTagSetV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeTagSetV1)}");
                volumeTagSet = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeTagDeletedV1? volumeTagDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeTagDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeTagDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeTagDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeTagDeletedV1)}");
                volumeTagDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeUpdatedV1? volumeUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeUpdatedV1)}");
                volumeUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeSyncCreatedV1? volumeSyncCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeSyncCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeSyncCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeSyncCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeSyncCreatedV1)}");
                volumeSyncCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventVolumeSyncCanceledV1? volumeSyncCanceled = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.VolumeSyncCanceled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeSyncCanceledV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeSyncCanceledV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventVolumeSyncCanceledV1)}");
                volumeSyncCanceled = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingProjectCreatedV1? trainingProjectCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingProjectCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingProjectCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingProjectCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingProjectCreatedV1)}");
                trainingProjectCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingProjectDeletedV1? trainingProjectDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingProjectDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingProjectDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingProjectDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingProjectDeletedV1)}");
                trainingProjectDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobCreatedV1? trainingJobCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobCreatedV1)}");
                trainingJobCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobStoppedV1? trainingJobStopped = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobStopped)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobStoppedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobStoppedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobStoppedV1)}");
                trainingJobStopped = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobDeletedV1? trainingJobDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobDeletedV1)}");
                trainingJobDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobUpdatedV1? trainingJobUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobUpdatedV1)}");
                trainingJobUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? trainingJobArtifactsDownloaded = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobArtifactsDownloaded)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1)}");
                trainingJobArtifactsDownloaded = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? trainingJobInteractiveSessionStarted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobInteractiveSessionStarted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1)}");
                trainingJobInteractiveSessionStarted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? trainingJobCheckpointTtlUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointTtlUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1)}");
                trainingJobCheckpointTtlUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? loopsCheckpointTtlUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointTtlUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1)}");
                loopsCheckpointTtlUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? trainingJobCheckpointDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1)}");
                trainingJobCheckpointDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? loopsCheckpointDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsCheckpointDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1)}");
                loopsCheckpointDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? trainingJobCheckpointDeployed = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrainingJobCheckpointDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1)}");
                trainingJobCheckpointDeployed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? loopsCheckpointDeployed = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsCheckpointDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsCheckpointDeployedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1)}");
                loopsCheckpointDeployed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsRunCreatedV1? loopsRunCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsRunCreatedV1)}");
                loopsRunCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsRunDeactivatedV1? loopsRunDeactivated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunDeactivatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsRunDeactivatedV1)}");
                loopsRunDeactivated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsSamplerCreatedV1? loopsSamplerCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsSamplerCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsSamplerCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsSamplerCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsSamplerCreatedV1)}");
                loopsSamplerCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? loopsSamplerDeactivated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsSamplerDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1)}");
                loopsSamplerDeactivated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsRunRenamedV1? loopsRunRenamed = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunRenamed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunRenamedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunRenamedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsRunRenamedV1)}");
                loopsRunRenamed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventLoopsRunDeletedV1? loopsRunDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.LoopsRunDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventLoopsRunDeletedV1)}");
                loopsRunDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? teamTrainingGpuCapacityUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TeamTrainingGpuCapacityUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1)}");
                teamTrainingGpuCapacityUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? organizationCheckpointTtlPolicyUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationCheckpointTtlPolicyUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1)}");
                organizationCheckpointTtlPolicyUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTelemetryExportCreatedV1? telemetryExportCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTelemetryExportCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTelemetryExportCreatedV1)}");
                telemetryExportCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTelemetryExportUpdatedV1? telemetryExportUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTelemetryExportUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1)}");
                telemetryExportUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTelemetryExportDeletedV1? telemetryExportDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TelemetryExportDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTelemetryExportDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTelemetryExportDeletedV1)}");
                telemetryExportDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventServiceAccountCreatedV1? serviceAccountCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventServiceAccountCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventServiceAccountCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventServiceAccountCreatedV1)}");
                serviceAccountCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventServiceAccountUpdatedV1? serviceAccountUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventServiceAccountUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventServiceAccountUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventServiceAccountUpdatedV1)}");
                serviceAccountUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventServiceAccountDeletedV1? serviceAccountDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.ServiceAccountDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventServiceAccountDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventServiceAccountDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventServiceAccountDeletedV1)}");
                serviceAccountDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventIdentityProviderCreatedV1? identityProviderCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventIdentityProviderCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventIdentityProviderCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventIdentityProviderCreatedV1)}");
                identityProviderCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventIdentityProviderUpdatedV1? identityProviderUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventIdentityProviderUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventIdentityProviderUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventIdentityProviderUpdatedV1)}");
                identityProviderUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventIdentityProviderDeletedV1? identityProviderDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.IdentityProviderDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventIdentityProviderDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventIdentityProviderDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventIdentityProviderDeletedV1)}");
                identityProviderDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrustRuleCreatedV1? trustRuleCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrustRuleCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrustRuleCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrustRuleCreatedV1)}");
                trustRuleCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrustRuleUpdatedV1? trustRuleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrustRuleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrustRuleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrustRuleUpdatedV1)}");
                trustRuleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventTrustRuleDeletedV1? trustRuleDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.TrustRuleDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrustRuleDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrustRuleDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventTrustRuleDeletedV1)}");
                trustRuleDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventCustomRoleCreatedV1? customRoleCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventCustomRoleCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventCustomRoleCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventCustomRoleCreatedV1)}");
                customRoleCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventCustomRoleUpdatedV1? customRoleUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventCustomRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventCustomRoleUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventCustomRoleUpdatedV1)}");
                customRoleUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventCustomRoleDeletedV1? customRoleDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.CustomRoleDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventCustomRoleDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventCustomRoleDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventCustomRoleDeletedV1)}");
                customRoleDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventRoleAssignmentCreatedV1? roleAssignmentCreated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.RoleAssignmentCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventRoleAssignmentCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventRoleAssignmentCreatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventRoleAssignmentCreatedV1)}");
                roleAssignmentCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventRoleAssignmentDeletedV1? roleAssignmentDeleted = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.RoleAssignmentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventRoleAssignmentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventRoleAssignmentDeletedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventRoleAssignmentDeletedV1)}");
                roleAssignmentDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? organizationAccessSettingsUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationAccessSettingsUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1)}");
                organizationAccessSettingsUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? organizationDefaultRolesUpdated = default;
            if (discriminator?.EventType == global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType.OrganizationDefaultRolesUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1)}");
                organizationDefaultRolesUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Baseten.EventData(
                discriminator?.EventType,
                modelDeployed,

                modelDeploymentActivated,

                modelDeploymentDeactivated,

                modelDeploymentRetried,

                modelDeploymentPromoted,

                modelDeploymentAutoscalingSettingsChanged,

                modelDeploymentRequestBackpressureSettingsChanged,

                modelDeploymentInstanceTypeChanged,

                modelDeploymentDeleted,

                modelDeleted,

                modelRenamed,

                chainDeployed,

                chainDeploymentActivated,

                chainDeploymentDeactivated,

                chainDeploymentPromoted,

                chainletAutoscalingSettingsChanged,

                chainletInstanceTypeChanged,

                chainDeploymentDeleted,

                chainDeleted,

                chainEnvironmentCreated,

                chainEnvironmentUpdated,

                secretUpdated,

                secretDeleted,

                apiKeyCreated,

                apiKeyDeleted,

                apiKeyLifetimeLimitsUpdated,

                organizationApiKeySettingsUpdated,

                organizationIpAllowlistUpdated,

                teamIpAllowlistUpdated,

                gatewayEndpointCreated,

                gatewayEndpointUpdated,

                gatewayEndpointDeleted,

                providerConnectionCreated,

                providerConnectionUpdated,

                providerConnectionDeleted,

                gridMachineUserCreated,

                gridMachineUserUpdated,

                gridMachineUserDeleted,

                gridGuardrailCreated,

                gridGuardrailUpdated,

                gridGuardrailDeleted,

                userInvited,

                userJoinedOrganization,

                webhookSigningSecretCreated,

                webhookSigningSecretRotated,

                webhookSigningSecretDeleted,

                userRoleUpdated,

                userTeamRoleUpdated,

                userRemovedFromTeam,

                userRemoved,

                invitedUserRoleUpdated,

                invitedUserTeamRoleUpdated,

                invitedUserRemovedFromTeam,

                invitedUserRemoved,

                teamCreated,

                teamUpdated,

                teamDeleted,

                directoryGroupRoleUpdated,

                requireGroupBasedAdminsEnabled,

                environmentCreated,

                environmentUpdated,

                environmentDeleted,

                replicaTerminated,

                modelPromotionControlAction,

                sshCertificateSigned,

                volumeDeleted,

                volumeVersionDeleted,

                volumeVersionRestored,

                volumeTagSet,

                volumeTagDeleted,

                volumeUpdated,

                volumeSyncCreated,

                volumeSyncCanceled,

                trainingProjectCreated,

                trainingProjectDeleted,

                trainingJobCreated,

                trainingJobStopped,

                trainingJobDeleted,

                trainingJobUpdated,

                trainingJobArtifactsDownloaded,

                trainingJobInteractiveSessionStarted,

                trainingJobCheckpointTtlUpdated,

                loopsCheckpointTtlUpdated,

                trainingJobCheckpointDeleted,

                loopsCheckpointDeleted,

                trainingJobCheckpointDeployed,

                loopsCheckpointDeployed,

                loopsRunCreated,

                loopsRunDeactivated,

                loopsSamplerCreated,

                loopsSamplerDeactivated,

                loopsRunRenamed,

                loopsRunDeleted,

                teamTrainingGpuCapacityUpdated,

                organizationCheckpointTtlPolicyUpdated,

                telemetryExportCreated,

                telemetryExportUpdated,

                telemetryExportDeleted,

                serviceAccountCreated,

                serviceAccountUpdated,

                serviceAccountDeleted,

                identityProviderCreated,

                identityProviderUpdated,

                identityProviderDeleted,

                trustRuleCreated,

                trustRuleUpdated,

                trustRuleDeleted,

                customRoleCreated,

                customRoleUpdated,

                customRoleDeleted,

                roleAssignmentCreated,

                roleAssignmentDeleted,

                organizationAccessSettingsUpdated,

                organizationDefaultRolesUpdated
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Baseten.EventData value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsModelDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeployedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeployedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeployed(), typeInfo);
            }
            else if (value.IsModelDeploymentActivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentActivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentActivatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentActivatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentActivated(), typeInfo);
            }
            else if (value.IsModelDeploymentDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentDeactivatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentDeactivated(), typeInfo);
            }
            else if (value.IsModelDeploymentRetried)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentRetriedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentRetriedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentRetriedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentRetried(), typeInfo);
            }
            else if (value.IsModelDeploymentPromoted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentPromotedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentPromotedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentPromotedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentPromoted(), typeInfo);
            }
            else if (value.IsModelDeploymentAutoscalingSettingsChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentAutoscalingSettingsChanged(), typeInfo);
            }
            else if (value.IsModelDeploymentRequestBackpressureSettingsChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentRequestBackpressureSettingsChanged(), typeInfo);
            }
            else if (value.IsModelDeploymentInstanceTypeChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentInstanceTypeChanged(), typeInfo);
            }
            else if (value.IsModelDeploymentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeploymentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeploymentDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeploymentDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeploymentDeleted(), typeInfo);
            }
            else if (value.IsModelDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelDeleted(), typeInfo);
            }
            else if (value.IsModelRenamed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelRenamedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelRenamedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelRenamedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelRenamed(), typeInfo);
            }
            else if (value.IsChainDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeployedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainDeployedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainDeployed(), typeInfo);
            }
            else if (value.IsChainDeploymentActivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentActivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentActivatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainDeploymentActivatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainDeploymentActivated(), typeInfo);
            }
            else if (value.IsChainDeploymentDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentDeactivatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainDeploymentDeactivated(), typeInfo);
            }
            else if (value.IsChainDeploymentPromoted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentPromotedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentPromotedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainDeploymentPromotedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainDeploymentPromoted(), typeInfo);
            }
            else if (value.IsChainletAutoscalingSettingsChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainletAutoscalingSettingsChanged(), typeInfo);
            }
            else if (value.IsChainletInstanceTypeChanged)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainletInstanceTypeChangedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainletInstanceTypeChanged(), typeInfo);
            }
            else if (value.IsChainDeploymentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeploymentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeploymentDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainDeploymentDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainDeploymentDeleted(), typeInfo);
            }
            else if (value.IsChainDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainDeleted(), typeInfo);
            }
            else if (value.IsChainEnvironmentCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainEnvironmentCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainEnvironmentCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainEnvironmentCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainEnvironmentCreated(), typeInfo);
            }
            else if (value.IsChainEnvironmentUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventChainEnvironmentUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChainEnvironmentUpdated(), typeInfo);
            }
            else if (value.IsSecretUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventSecretUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventSecretUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventSecretUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSecretUpdated(), typeInfo);
            }
            else if (value.IsSecretDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventSecretDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventSecretDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventSecretDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSecretDeleted(), typeInfo);
            }
            else if (value.IsApiKeyCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventApiKeyCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventApiKeyCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventApiKeyCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickApiKeyCreated(), typeInfo);
            }
            else if (value.IsApiKeyDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventApiKeyDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventApiKeyDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventApiKeyDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickApiKeyDeleted(), typeInfo);
            }
            else if (value.IsApiKeyLifetimeLimitsUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickApiKeyLifetimeLimitsUpdated(), typeInfo);
            }
            else if (value.IsOrganizationApiKeySettingsUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrganizationApiKeySettingsUpdated(), typeInfo);
            }
            else if (value.IsOrganizationIpAllowlistUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrganizationIpAllowlistUpdated(), typeInfo);
            }
            else if (value.IsTeamIpAllowlistUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTeamIpAllowlistUpdated(), typeInfo);
            }
            else if (value.IsGatewayEndpointCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGatewayEndpointCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGatewayEndpointCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGatewayEndpointCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGatewayEndpointCreated(), typeInfo);
            }
            else if (value.IsGatewayEndpointUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGatewayEndpointUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGatewayEndpointUpdated(), typeInfo);
            }
            else if (value.IsGatewayEndpointDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGatewayEndpointDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGatewayEndpointDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGatewayEndpointDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGatewayEndpointDeleted(), typeInfo);
            }
            else if (value.IsProviderConnectionCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventProviderConnectionCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventProviderConnectionCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventProviderConnectionCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickProviderConnectionCreated(), typeInfo);
            }
            else if (value.IsProviderConnectionUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventProviderConnectionUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventProviderConnectionUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventProviderConnectionUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickProviderConnectionUpdated(), typeInfo);
            }
            else if (value.IsProviderConnectionDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventProviderConnectionDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventProviderConnectionDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventProviderConnectionDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickProviderConnectionDeleted(), typeInfo);
            }
            else if (value.IsGridMachineUserCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridMachineUserCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridMachineUserCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGridMachineUserCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGridMachineUserCreated(), typeInfo);
            }
            else if (value.IsGridMachineUserUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridMachineUserUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridMachineUserUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGridMachineUserUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGridMachineUserUpdated(), typeInfo);
            }
            else if (value.IsGridMachineUserDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridMachineUserDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridMachineUserDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGridMachineUserDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGridMachineUserDeleted(), typeInfo);
            }
            else if (value.IsGridGuardrailCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridGuardrailCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridGuardrailCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGridGuardrailCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGridGuardrailCreated(), typeInfo);
            }
            else if (value.IsGridGuardrailUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridGuardrailUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridGuardrailUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGridGuardrailUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGridGuardrailUpdated(), typeInfo);
            }
            else if (value.IsGridGuardrailDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventGridGuardrailDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventGridGuardrailDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventGridGuardrailDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGridGuardrailDeleted(), typeInfo);
            }
            else if (value.IsUserInvited)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserInvitedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserInvitedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventUserInvitedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserInvited(), typeInfo);
            }
            else if (value.IsUserJoinedOrganization)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserJoinedOrganizationV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserJoinedOrganizationV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventUserJoinedOrganizationV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserJoinedOrganization(), typeInfo);
            }
            else if (value.IsWebhookSigningSecretCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebhookSigningSecretCreated(), typeInfo);
            }
            else if (value.IsWebhookSigningSecretRotated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebhookSigningSecretRotated(), typeInfo);
            }
            else if (value.IsWebhookSigningSecretDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebhookSigningSecretDeleted(), typeInfo);
            }
            else if (value.IsUserRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserRoleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventUserRoleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserRoleUpdated(), typeInfo);
            }
            else if (value.IsUserTeamRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserTeamRoleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserTeamRoleUpdated(), typeInfo);
            }
            else if (value.IsUserRemovedFromTeam)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserRemovedFromTeamV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserRemovedFromTeamV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventUserRemovedFromTeamV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserRemovedFromTeam(), typeInfo);
            }
            else if (value.IsUserRemoved)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventUserRemovedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventUserRemovedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventUserRemovedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserRemoved(), typeInfo);
            }
            else if (value.IsInvitedUserRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInvitedUserRoleUpdated(), typeInfo);
            }
            else if (value.IsInvitedUserTeamRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInvitedUserTeamRoleUpdated(), typeInfo);
            }
            else if (value.IsInvitedUserRemovedFromTeam)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInvitedUserRemovedFromTeam(), typeInfo);
            }
            else if (value.IsInvitedUserRemoved)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventInvitedUserRemovedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventInvitedUserRemovedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventInvitedUserRemovedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInvitedUserRemoved(), typeInfo);
            }
            else if (value.IsTeamCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTeamCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTeamCreated(), typeInfo);
            }
            else if (value.IsTeamUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTeamUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTeamUpdated(), typeInfo);
            }
            else if (value.IsTeamDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTeamDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTeamDeleted(), typeInfo);
            }
            else if (value.IsDirectoryGroupRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDirectoryGroupRoleUpdated(), typeInfo);
            }
            else if (value.IsRequireGroupBasedAdminsEnabled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRequireGroupBasedAdminsEnabled(), typeInfo);
            }
            else if (value.IsEnvironmentCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventEnvironmentCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventEnvironmentCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventEnvironmentCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEnvironmentCreated(), typeInfo);
            }
            else if (value.IsEnvironmentUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventEnvironmentUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventEnvironmentUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventEnvironmentUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEnvironmentUpdated(), typeInfo);
            }
            else if (value.IsEnvironmentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventEnvironmentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventEnvironmentDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventEnvironmentDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEnvironmentDeleted(), typeInfo);
            }
            else if (value.IsReplicaTerminated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventReplicaTerminatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventReplicaTerminatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventReplicaTerminatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickReplicaTerminated(), typeInfo);
            }
            else if (value.IsModelPromotionControlAction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventModelPromotionControlActionV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventModelPromotionControlActionV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventModelPromotionControlActionV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelPromotionControlAction(), typeInfo);
            }
            else if (value.IsSshCertificateSigned)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventSshCertificateSignedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventSshCertificateSignedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventSshCertificateSignedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSshCertificateSigned(), typeInfo);
            }
            else if (value.IsVolumeDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeDeleted(), typeInfo);
            }
            else if (value.IsVolumeVersionDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeVersionDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeVersionDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeVersionDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeVersionDeleted(), typeInfo);
            }
            else if (value.IsVolumeVersionRestored)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeVersionRestoredV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeVersionRestoredV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeVersionRestoredV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeVersionRestored(), typeInfo);
            }
            else if (value.IsVolumeTagSet)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeTagSetV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeTagSetV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeTagSetV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeTagSet(), typeInfo);
            }
            else if (value.IsVolumeTagDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeTagDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeTagDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeTagDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeTagDeleted(), typeInfo);
            }
            else if (value.IsVolumeUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeUpdated(), typeInfo);
            }
            else if (value.IsVolumeSyncCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeSyncCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeSyncCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeSyncCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeSyncCreated(), typeInfo);
            }
            else if (value.IsVolumeSyncCanceled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventVolumeSyncCanceledV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventVolumeSyncCanceledV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventVolumeSyncCanceledV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVolumeSyncCanceled(), typeInfo);
            }
            else if (value.IsTrainingProjectCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingProjectCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingProjectCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingProjectCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingProjectCreated(), typeInfo);
            }
            else if (value.IsTrainingProjectDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingProjectDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingProjectDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingProjectDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingProjectDeleted(), typeInfo);
            }
            else if (value.IsTrainingJobCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobCreated(), typeInfo);
            }
            else if (value.IsTrainingJobStopped)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobStoppedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobStoppedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobStoppedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobStopped(), typeInfo);
            }
            else if (value.IsTrainingJobDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobDeleted(), typeInfo);
            }
            else if (value.IsTrainingJobUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobUpdated(), typeInfo);
            }
            else if (value.IsTrainingJobArtifactsDownloaded)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobArtifactsDownloaded(), typeInfo);
            }
            else if (value.IsTrainingJobInteractiveSessionStarted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobInteractiveSessionStarted(), typeInfo);
            }
            else if (value.IsTrainingJobCheckpointTtlUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobCheckpointTtlUpdated(), typeInfo);
            }
            else if (value.IsLoopsCheckpointTtlUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsCheckpointTtlUpdated(), typeInfo);
            }
            else if (value.IsTrainingJobCheckpointDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobCheckpointDeleted(), typeInfo);
            }
            else if (value.IsLoopsCheckpointDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsCheckpointDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsCheckpointDeleted(), typeInfo);
            }
            else if (value.IsTrainingJobCheckpointDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrainingJobCheckpointDeployed(), typeInfo);
            }
            else if (value.IsLoopsCheckpointDeployed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsCheckpointDeployedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsCheckpointDeployed(), typeInfo);
            }
            else if (value.IsLoopsRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsRunCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsRunCreated(), typeInfo);
            }
            else if (value.IsLoopsRunDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunDeactivatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsRunDeactivatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsRunDeactivated(), typeInfo);
            }
            else if (value.IsLoopsSamplerCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsSamplerCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsSamplerCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsSamplerCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsSamplerCreated(), typeInfo);
            }
            else if (value.IsLoopsSamplerDeactivated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsSamplerDeactivated(), typeInfo);
            }
            else if (value.IsLoopsRunRenamed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunRenamedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunRenamedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsRunRenamedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsRunRenamed(), typeInfo);
            }
            else if (value.IsLoopsRunDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventLoopsRunDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventLoopsRunDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventLoopsRunDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLoopsRunDeleted(), typeInfo);
            }
            else if (value.IsTeamTrainingGpuCapacityUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTeamTrainingGpuCapacityUpdated(), typeInfo);
            }
            else if (value.IsOrganizationCheckpointTtlPolicyUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrganizationCheckpointTtlPolicyUpdated(), typeInfo);
            }
            else if (value.IsTelemetryExportCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTelemetryExportCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTelemetryExportCreated(), typeInfo);
            }
            else if (value.IsTelemetryExportUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTelemetryExportUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTelemetryExportUpdated(), typeInfo);
            }
            else if (value.IsTelemetryExportDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTelemetryExportDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTelemetryExportDeleted(), typeInfo);
            }
            else if (value.IsServiceAccountCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventServiceAccountCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventServiceAccountCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventServiceAccountCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickServiceAccountCreated(), typeInfo);
            }
            else if (value.IsServiceAccountUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventServiceAccountUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventServiceAccountUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventServiceAccountUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickServiceAccountUpdated(), typeInfo);
            }
            else if (value.IsServiceAccountDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventServiceAccountDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventServiceAccountDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventServiceAccountDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickServiceAccountDeleted(), typeInfo);
            }
            else if (value.IsIdentityProviderCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventIdentityProviderCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventIdentityProviderCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventIdentityProviderCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIdentityProviderCreated(), typeInfo);
            }
            else if (value.IsIdentityProviderUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventIdentityProviderUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventIdentityProviderUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventIdentityProviderUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIdentityProviderUpdated(), typeInfo);
            }
            else if (value.IsIdentityProviderDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventIdentityProviderDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventIdentityProviderDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventIdentityProviderDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIdentityProviderDeleted(), typeInfo);
            }
            else if (value.IsTrustRuleCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrustRuleCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrustRuleCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrustRuleCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrustRuleCreated(), typeInfo);
            }
            else if (value.IsTrustRuleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrustRuleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrustRuleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrustRuleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrustRuleUpdated(), typeInfo);
            }
            else if (value.IsTrustRuleDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventTrustRuleDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventTrustRuleDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventTrustRuleDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrustRuleDeleted(), typeInfo);
            }
            else if (value.IsCustomRoleCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventCustomRoleCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventCustomRoleCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventCustomRoleCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCustomRoleCreated(), typeInfo);
            }
            else if (value.IsCustomRoleUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventCustomRoleUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventCustomRoleUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventCustomRoleUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCustomRoleUpdated(), typeInfo);
            }
            else if (value.IsCustomRoleDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventCustomRoleDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventCustomRoleDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventCustomRoleDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCustomRoleDeleted(), typeInfo);
            }
            else if (value.IsRoleAssignmentCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventRoleAssignmentCreatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventRoleAssignmentCreatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventRoleAssignmentCreatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRoleAssignmentCreated(), typeInfo);
            }
            else if (value.IsRoleAssignmentDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventRoleAssignmentDeletedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventRoleAssignmentDeletedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventRoleAssignmentDeletedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRoleAssignmentDeleted(), typeInfo);
            }
            else if (value.IsOrganizationAccessSettingsUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrganizationAccessSettingsUpdated(), typeInfo);
            }
            else if (value.IsOrganizationDefaultRolesUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrganizationDefaultRolesUpdated(), typeInfo);
            }
        }
    }
}
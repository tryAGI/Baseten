#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    /// Structured details of the action, discriminated by `event_type`.
    /// </summary>
    public readonly partial struct EventData : global::System.IEquatable<EventData>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType? EventType { get; }

        /// <summary>
        /// A model deployment was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeployedV1? ModelDeployed { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeployedV1? ModelDeployed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeployed))]
#endif
        public bool IsModelDeployed => ModelDeployed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeployed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeployedV1? value)
        {
            value = ModelDeployed;
            return IsModelDeployed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeployedV1 PickModelDeployed() => ModelDeployed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeployed' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment was activated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentActivatedV1? ModelDeploymentActivated { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentActivatedV1? ModelDeploymentActivated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentActivated))]
#endif
        public bool IsModelDeploymentActivated => ModelDeploymentActivated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentActivated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentActivatedV1? value)
        {
            value = ModelDeploymentActivated;
            return IsModelDeploymentActivated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentActivatedV1 PickModelDeploymentActivated() => ModelDeploymentActivated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentActivated' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment was deactivated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? ModelDeploymentDeactivated { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? ModelDeploymentDeactivated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentDeactivated))]
#endif
        public bool IsModelDeploymentDeactivated => ModelDeploymentDeactivated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentDeactivated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? value)
        {
            value = ModelDeploymentDeactivated;
            return IsModelDeploymentDeactivated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentDeactivatedV1 PickModelDeploymentDeactivated() => ModelDeploymentDeactivated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentDeactivated' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment build was retried.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentRetriedV1? ModelDeploymentRetried { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentRetriedV1? ModelDeploymentRetried { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentRetried))]
#endif
        public bool IsModelDeploymentRetried => ModelDeploymentRetried != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentRetried(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentRetriedV1? value)
        {
            value = ModelDeploymentRetried;
            return IsModelDeploymentRetried;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentRetriedV1 PickModelDeploymentRetried() => ModelDeploymentRetried is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentRetried' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment was promoted to an environment.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentPromotedV1? ModelDeploymentPromoted { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentPromotedV1? ModelDeploymentPromoted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentPromoted))]
#endif
        public bool IsModelDeploymentPromoted => ModelDeploymentPromoted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentPromoted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentPromotedV1? value)
        {
            value = ModelDeploymentPromoted;
            return IsModelDeploymentPromoted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentPromotedV1 PickModelDeploymentPromoted() => ModelDeploymentPromoted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentPromoted' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment's autoscaling settings were changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? ModelDeploymentAutoscalingSettingsChanged { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? ModelDeploymentAutoscalingSettingsChanged { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentAutoscalingSettingsChanged))]
#endif
        public bool IsModelDeploymentAutoscalingSettingsChanged => ModelDeploymentAutoscalingSettingsChanged != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentAutoscalingSettingsChanged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? value)
        {
            value = ModelDeploymentAutoscalingSettingsChanged;
            return IsModelDeploymentAutoscalingSettingsChanged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1 PickModelDeploymentAutoscalingSettingsChanged() => ModelDeploymentAutoscalingSettingsChanged is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentAutoscalingSettingsChanged' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment's request backpressure settings were changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? ModelDeploymentRequestBackpressureSettingsChanged { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? ModelDeploymentRequestBackpressureSettingsChanged { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentRequestBackpressureSettingsChanged))]
#endif
        public bool IsModelDeploymentRequestBackpressureSettingsChanged => ModelDeploymentRequestBackpressureSettingsChanged != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentRequestBackpressureSettingsChanged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? value)
        {
            value = ModelDeploymentRequestBackpressureSettingsChanged;
            return IsModelDeploymentRequestBackpressureSettingsChanged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1 PickModelDeploymentRequestBackpressureSettingsChanged() => ModelDeploymentRequestBackpressureSettingsChanged is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentRequestBackpressureSettingsChanged' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment's instance type was changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? ModelDeploymentInstanceTypeChanged { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? ModelDeploymentInstanceTypeChanged { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentInstanceTypeChanged))]
#endif
        public bool IsModelDeploymentInstanceTypeChanged => ModelDeploymentInstanceTypeChanged != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentInstanceTypeChanged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? value)
        {
            value = ModelDeploymentInstanceTypeChanged;
            return IsModelDeploymentInstanceTypeChanged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1 PickModelDeploymentInstanceTypeChanged() => ModelDeploymentInstanceTypeChanged is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentInstanceTypeChanged' but the value was {ToString()}.");

        /// <summary>
        /// A model deployment was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeploymentDeletedV1? ModelDeploymentDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeploymentDeletedV1? ModelDeploymentDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeploymentDeleted))]
#endif
        public bool IsModelDeploymentDeleted => ModelDeploymentDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeploymentDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeploymentDeletedV1? value)
        {
            value = ModelDeploymentDeleted;
            return IsModelDeploymentDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeploymentDeletedV1 PickModelDeploymentDeleted() => ModelDeploymentDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeploymentDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A model was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelDeletedV1? ModelDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventModelDeletedV1? ModelDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelDeleted))]
#endif
        public bool IsModelDeleted => ModelDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelDeletedV1? value)
        {
            value = ModelDeleted;
            return IsModelDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelDeletedV1 PickModelDeleted() => ModelDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A model was renamed. `model_name` is the new name.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelRenamedV1? ModelRenamed { get; init; }
#else
        public global::Baseten.AuditLogEventModelRenamedV1? ModelRenamed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelRenamed))]
#endif
        public bool IsModelRenamed => ModelRenamed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelRenamed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelRenamedV1? value)
        {
            value = ModelRenamed;
            return IsModelRenamed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelRenamedV1 PickModelRenamed() => ModelRenamed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelRenamed' but the value was {ToString()}.");

        /// <summary>
        /// A chain deployment was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainDeployedV1? ChainDeployed { get; init; }
#else
        public global::Baseten.AuditLogEventChainDeployedV1? ChainDeployed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainDeployed))]
#endif
        public bool IsChainDeployed => ChainDeployed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainDeployed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainDeployedV1? value)
        {
            value = ChainDeployed;
            return IsChainDeployed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeployedV1 PickChainDeployed() => ChainDeployed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainDeployed' but the value was {ToString()}.");

        /// <summary>
        /// A chain deployment was activated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainDeploymentActivatedV1? ChainDeploymentActivated { get; init; }
#else
        public global::Baseten.AuditLogEventChainDeploymentActivatedV1? ChainDeploymentActivated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainDeploymentActivated))]
#endif
        public bool IsChainDeploymentActivated => ChainDeploymentActivated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainDeploymentActivated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainDeploymentActivatedV1? value)
        {
            value = ChainDeploymentActivated;
            return IsChainDeploymentActivated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentActivatedV1 PickChainDeploymentActivated() => ChainDeploymentActivated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainDeploymentActivated' but the value was {ToString()}.");

        /// <summary>
        /// A chain deployment was deactivated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? ChainDeploymentDeactivated { get; init; }
#else
        public global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? ChainDeploymentDeactivated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainDeploymentDeactivated))]
#endif
        public bool IsChainDeploymentDeactivated => ChainDeploymentDeactivated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainDeploymentDeactivated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? value)
        {
            value = ChainDeploymentDeactivated;
            return IsChainDeploymentDeactivated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentDeactivatedV1 PickChainDeploymentDeactivated() => ChainDeploymentDeactivated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainDeploymentDeactivated' but the value was {ToString()}.");

        /// <summary>
        /// A chain deployment was promoted to an environment.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainDeploymentPromotedV1? ChainDeploymentPromoted { get; init; }
#else
        public global::Baseten.AuditLogEventChainDeploymentPromotedV1? ChainDeploymentPromoted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainDeploymentPromoted))]
#endif
        public bool IsChainDeploymentPromoted => ChainDeploymentPromoted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainDeploymentPromoted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainDeploymentPromotedV1? value)
        {
            value = ChainDeploymentPromoted;
            return IsChainDeploymentPromoted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentPromotedV1 PickChainDeploymentPromoted() => ChainDeploymentPromoted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainDeploymentPromoted' but the value was {ToString()}.");

        /// <summary>
        /// A chainlet's autoscaling settings were changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? ChainletAutoscalingSettingsChanged { get; init; }
#else
        public global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? ChainletAutoscalingSettingsChanged { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainletAutoscalingSettingsChanged))]
#endif
        public bool IsChainletAutoscalingSettingsChanged => ChainletAutoscalingSettingsChanged != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainletAutoscalingSettingsChanged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? value)
        {
            value = ChainletAutoscalingSettingsChanged;
            return IsChainletAutoscalingSettingsChanged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1 PickChainletAutoscalingSettingsChanged() => ChainletAutoscalingSettingsChanged is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainletAutoscalingSettingsChanged' but the value was {ToString()}.");

        /// <summary>
        /// A chainlet's instance type was changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? ChainletInstanceTypeChanged { get; init; }
#else
        public global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? ChainletInstanceTypeChanged { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainletInstanceTypeChanged))]
#endif
        public bool IsChainletInstanceTypeChanged => ChainletInstanceTypeChanged != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainletInstanceTypeChanged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? value)
        {
            value = ChainletInstanceTypeChanged;
            return IsChainletInstanceTypeChanged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainletInstanceTypeChangedV1 PickChainletInstanceTypeChanged() => ChainletInstanceTypeChanged is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainletInstanceTypeChanged' but the value was {ToString()}.");

        /// <summary>
        /// A chain deployment was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainDeploymentDeletedV1? ChainDeploymentDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventChainDeploymentDeletedV1? ChainDeploymentDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainDeploymentDeleted))]
#endif
        public bool IsChainDeploymentDeleted => ChainDeploymentDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainDeploymentDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainDeploymentDeletedV1? value)
        {
            value = ChainDeploymentDeleted;
            return IsChainDeploymentDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeploymentDeletedV1 PickChainDeploymentDeleted() => ChainDeploymentDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainDeploymentDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A chain was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainDeletedV1? ChainDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventChainDeletedV1? ChainDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainDeleted))]
#endif
        public bool IsChainDeleted => ChainDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainDeletedV1? value)
        {
            value = ChainDeleted;
            return IsChainDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainDeletedV1 PickChainDeleted() => ChainDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A chain environment was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainEnvironmentCreatedV1? ChainEnvironmentCreated { get; init; }
#else
        public global::Baseten.AuditLogEventChainEnvironmentCreatedV1? ChainEnvironmentCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainEnvironmentCreated))]
#endif
        public bool IsChainEnvironmentCreated => ChainEnvironmentCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainEnvironmentCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainEnvironmentCreatedV1? value)
        {
            value = ChainEnvironmentCreated;
            return IsChainEnvironmentCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainEnvironmentCreatedV1 PickChainEnvironmentCreated() => ChainEnvironmentCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainEnvironmentCreated' but the value was {ToString()}.");

        /// <summary>
        /// A chain environment was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? ChainEnvironmentUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? ChainEnvironmentUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ChainEnvironmentUpdated))]
#endif
        public bool IsChainEnvironmentUpdated => ChainEnvironmentUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChainEnvironmentUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? value)
        {
            value = ChainEnvironmentUpdated;
            return IsChainEnvironmentUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventChainEnvironmentUpdatedV1 PickChainEnvironmentUpdated() => ChainEnvironmentUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ChainEnvironmentUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A secret was created or updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventSecretUpdatedV1? SecretUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventSecretUpdatedV1? SecretUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SecretUpdated))]
#endif
        public bool IsSecretUpdated => SecretUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSecretUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventSecretUpdatedV1? value)
        {
            value = SecretUpdated;
            return IsSecretUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventSecretUpdatedV1 PickSecretUpdated() => SecretUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SecretUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A secret was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventSecretDeletedV1? SecretDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventSecretDeletedV1? SecretDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SecretDeleted))]
#endif
        public bool IsSecretDeleted => SecretDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSecretDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventSecretDeletedV1? value)
        {
            value = SecretDeleted;
            return IsSecretDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventSecretDeletedV1 PickSecretDeleted() => SecretDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SecretDeleted' but the value was {ToString()}.");

        /// <summary>
        /// An API key was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventApiKeyCreatedV1? ApiKeyCreated { get; init; }
#else
        public global::Baseten.AuditLogEventApiKeyCreatedV1? ApiKeyCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiKeyCreated))]
#endif
        public bool IsApiKeyCreated => ApiKeyCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiKeyCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventApiKeyCreatedV1? value)
        {
            value = ApiKeyCreated;
            return IsApiKeyCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventApiKeyCreatedV1 PickApiKeyCreated() => ApiKeyCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKeyCreated' but the value was {ToString()}.");

        /// <summary>
        /// An API key was revoked.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventApiKeyDeletedV1? ApiKeyDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventApiKeyDeletedV1? ApiKeyDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiKeyDeleted))]
#endif
        public bool IsApiKeyDeleted => ApiKeyDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiKeyDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventApiKeyDeletedV1? value)
        {
            value = ApiKeyDeleted;
            return IsApiKeyDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventApiKeyDeletedV1 PickApiKeyDeleted() => ApiKeyDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKeyDeleted' but the value was {ToString()}.");

        /// <summary>
        /// An administrator updated the organization's API key lifetime limits.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? ApiKeyLifetimeLimitsUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? ApiKeyLifetimeLimitsUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiKeyLifetimeLimitsUpdated))]
#endif
        public bool IsApiKeyLifetimeLimitsUpdated => ApiKeyLifetimeLimitsUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiKeyLifetimeLimitsUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? value)
        {
            value = ApiKeyLifetimeLimitsUpdated;
            return IsApiKeyLifetimeLimitsUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1 PickApiKeyLifetimeLimitsUpdated() => ApiKeyLifetimeLimitsUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKeyLifetimeLimitsUpdated' but the value was {ToString()}.");

        /// <summary>
        /// An administrator changed which classes of API key the organization allows creating.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? OrganizationApiKeySettingsUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? OrganizationApiKeySettingsUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationApiKeySettingsUpdated))]
#endif
        public bool IsOrganizationApiKeySettingsUpdated => OrganizationApiKeySettingsUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationApiKeySettingsUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? value)
        {
            value = OrganizationApiKeySettingsUpdated;
            return IsOrganizationApiKeySettingsUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1 PickOrganizationApiKeySettingsUpdated() => OrganizationApiKeySettingsUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationApiKeySettingsUpdated' but the value was {ToString()}.");

        /// <summary>
        /// An administrator changed the organization's inference IP allowlist.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? OrganizationIpAllowlistUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? OrganizationIpAllowlistUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationIpAllowlistUpdated))]
#endif
        public bool IsOrganizationIpAllowlistUpdated => OrganizationIpAllowlistUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationIpAllowlistUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? value)
        {
            value = OrganizationIpAllowlistUpdated;
            return IsOrganizationIpAllowlistUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1 PickOrganizationIpAllowlistUpdated() => OrganizationIpAllowlistUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationIpAllowlistUpdated' but the value was {ToString()}.");

        /// <summary>
        /// An administrator changed a team's inference IP allowlist.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? TeamIpAllowlistUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? TeamIpAllowlistUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TeamIpAllowlistUpdated))]
#endif
        public bool IsTeamIpAllowlistUpdated => TeamIpAllowlistUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTeamIpAllowlistUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? value)
        {
            value = TeamIpAllowlistUpdated;
            return IsTeamIpAllowlistUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1 PickTeamIpAllowlistUpdated() => TeamIpAllowlistUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TeamIpAllowlistUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A Frontier Gateway endpoint was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGatewayEndpointCreatedV1? GatewayEndpointCreated { get; init; }
#else
        public global::Baseten.AuditLogEventGatewayEndpointCreatedV1? GatewayEndpointCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GatewayEndpointCreated))]
#endif
        public bool IsGatewayEndpointCreated => GatewayEndpointCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGatewayEndpointCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGatewayEndpointCreatedV1? value)
        {
            value = GatewayEndpointCreated;
            return IsGatewayEndpointCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGatewayEndpointCreatedV1 PickGatewayEndpointCreated() => GatewayEndpointCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GatewayEndpointCreated' but the value was {ToString()}.");

        /// <summary>
        /// A Frontier Gateway endpoint was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? GatewayEndpointUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? GatewayEndpointUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GatewayEndpointUpdated))]
#endif
        public bool IsGatewayEndpointUpdated => GatewayEndpointUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGatewayEndpointUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? value)
        {
            value = GatewayEndpointUpdated;
            return IsGatewayEndpointUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGatewayEndpointUpdatedV1 PickGatewayEndpointUpdated() => GatewayEndpointUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GatewayEndpointUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A Frontier Gateway endpoint was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGatewayEndpointDeletedV1? GatewayEndpointDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventGatewayEndpointDeletedV1? GatewayEndpointDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GatewayEndpointDeleted))]
#endif
        public bool IsGatewayEndpointDeleted => GatewayEndpointDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGatewayEndpointDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGatewayEndpointDeletedV1? value)
        {
            value = GatewayEndpointDeleted;
            return IsGatewayEndpointDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGatewayEndpointDeletedV1 PickGatewayEndpointDeleted() => GatewayEndpointDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GatewayEndpointDeleted' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventProviderConnectionCreatedV1? ProviderConnectionCreated { get; init; }
#else
        public global::Baseten.AuditLogEventProviderConnectionCreatedV1? ProviderConnectionCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderConnectionCreated))]
#endif
        public bool IsProviderConnectionCreated => ProviderConnectionCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderConnectionCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventProviderConnectionCreatedV1? value)
        {
            value = ProviderConnectionCreated;
            return IsProviderConnectionCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventProviderConnectionCreatedV1 PickProviderConnectionCreated() => ProviderConnectionCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderConnectionCreated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventProviderConnectionUpdatedV1? ProviderConnectionUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventProviderConnectionUpdatedV1? ProviderConnectionUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderConnectionUpdated))]
#endif
        public bool IsProviderConnectionUpdated => ProviderConnectionUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderConnectionUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventProviderConnectionUpdatedV1? value)
        {
            value = ProviderConnectionUpdated;
            return IsProviderConnectionUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventProviderConnectionUpdatedV1 PickProviderConnectionUpdated() => ProviderConnectionUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderConnectionUpdated' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventProviderConnectionDeletedV1? ProviderConnectionDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventProviderConnectionDeletedV1? ProviderConnectionDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProviderConnectionDeleted))]
#endif
        public bool IsProviderConnectionDeleted => ProviderConnectionDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProviderConnectionDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventProviderConnectionDeletedV1? value)
        {
            value = ProviderConnectionDeleted;
            return IsProviderConnectionDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventProviderConnectionDeletedV1 PickProviderConnectionDeleted() => ProviderConnectionDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProviderConnectionDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A Grid machine user was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGridMachineUserCreatedV1? GridMachineUserCreated { get; init; }
#else
        public global::Baseten.AuditLogEventGridMachineUserCreatedV1? GridMachineUserCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GridMachineUserCreated))]
#endif
        public bool IsGridMachineUserCreated => GridMachineUserCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGridMachineUserCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGridMachineUserCreatedV1? value)
        {
            value = GridMachineUserCreated;
            return IsGridMachineUserCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridMachineUserCreatedV1 PickGridMachineUserCreated() => GridMachineUserCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GridMachineUserCreated' but the value was {ToString()}.");

        /// <summary>
        /// A Grid machine user was renamed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGridMachineUserUpdatedV1? GridMachineUserUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventGridMachineUserUpdatedV1? GridMachineUserUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GridMachineUserUpdated))]
#endif
        public bool IsGridMachineUserUpdated => GridMachineUserUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGridMachineUserUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGridMachineUserUpdatedV1? value)
        {
            value = GridMachineUserUpdated;
            return IsGridMachineUserUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridMachineUserUpdatedV1 PickGridMachineUserUpdated() => GridMachineUserUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GridMachineUserUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A Grid machine user was deleted, revoking its API keys.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGridMachineUserDeletedV1? GridMachineUserDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventGridMachineUserDeletedV1? GridMachineUserDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GridMachineUserDeleted))]
#endif
        public bool IsGridMachineUserDeleted => GridMachineUserDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGridMachineUserDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGridMachineUserDeletedV1? value)
        {
            value = GridMachineUserDeleted;
            return IsGridMachineUserDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridMachineUserDeletedV1 PickGridMachineUserDeleted() => GridMachineUserDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GridMachineUserDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A Grid guardrail was added to a team.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGridGuardrailCreatedV1? GridGuardrailCreated { get; init; }
#else
        public global::Baseten.AuditLogEventGridGuardrailCreatedV1? GridGuardrailCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GridGuardrailCreated))]
#endif
        public bool IsGridGuardrailCreated => GridGuardrailCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGridGuardrailCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGridGuardrailCreatedV1? value)
        {
            value = GridGuardrailCreated;
            return IsGridGuardrailCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridGuardrailCreatedV1 PickGridGuardrailCreated() => GridGuardrailCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GridGuardrailCreated' but the value was {ToString()}.");

        /// <summary>
        /// A Grid guardrail was renamed, reconfigured, or turned on or off.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGridGuardrailUpdatedV1? GridGuardrailUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventGridGuardrailUpdatedV1? GridGuardrailUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GridGuardrailUpdated))]
#endif
        public bool IsGridGuardrailUpdated => GridGuardrailUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGridGuardrailUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGridGuardrailUpdatedV1? value)
        {
            value = GridGuardrailUpdated;
            return IsGridGuardrailUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridGuardrailUpdatedV1 PickGridGuardrailUpdated() => GridGuardrailUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GridGuardrailUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A Grid guardrail was removed from a team.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventGridGuardrailDeletedV1? GridGuardrailDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventGridGuardrailDeletedV1? GridGuardrailDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GridGuardrailDeleted))]
#endif
        public bool IsGridGuardrailDeleted => GridGuardrailDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGridGuardrailDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventGridGuardrailDeletedV1? value)
        {
            value = GridGuardrailDeleted;
            return IsGridGuardrailDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventGridGuardrailDeletedV1 PickGridGuardrailDeleted() => GridGuardrailDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GridGuardrailDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A user was invited to the organization.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventUserInvitedV1? UserInvited { get; init; }
#else
        public global::Baseten.AuditLogEventUserInvitedV1? UserInvited { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserInvited))]
#endif
        public bool IsUserInvited => UserInvited != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserInvited(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventUserInvitedV1? value)
        {
            value = UserInvited;
            return IsUserInvited;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserInvitedV1 PickUserInvited() => UserInvited is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserInvited' but the value was {ToString()}.");

        /// <summary>
        /// A user joined the organization.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventUserJoinedOrganizationV1? UserJoinedOrganization { get; init; }
#else
        public global::Baseten.AuditLogEventUserJoinedOrganizationV1? UserJoinedOrganization { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserJoinedOrganization))]
#endif
        public bool IsUserJoinedOrganization => UserJoinedOrganization != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserJoinedOrganization(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventUserJoinedOrganizationV1? value)
        {
            value = UserJoinedOrganization;
            return IsUserJoinedOrganization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserJoinedOrganizationV1 PickUserJoinedOrganization() => UserJoinedOrganization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserJoinedOrganization' but the value was {ToString()}.");

        /// <summary>
        /// A webhook signing secret was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? WebhookSigningSecretCreated { get; init; }
#else
        public global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? WebhookSigningSecretCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebhookSigningSecretCreated))]
#endif
        public bool IsWebhookSigningSecretCreated => WebhookSigningSecretCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebhookSigningSecretCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? value)
        {
            value = WebhookSigningSecretCreated;
            return IsWebhookSigningSecretCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1 PickWebhookSigningSecretCreated() => WebhookSigningSecretCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebhookSigningSecretCreated' but the value was {ToString()}.");

        /// <summary>
        /// A webhook signing secret was rotated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? WebhookSigningSecretRotated { get; init; }
#else
        public global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? WebhookSigningSecretRotated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebhookSigningSecretRotated))]
#endif
        public bool IsWebhookSigningSecretRotated => WebhookSigningSecretRotated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebhookSigningSecretRotated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? value)
        {
            value = WebhookSigningSecretRotated;
            return IsWebhookSigningSecretRotated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1 PickWebhookSigningSecretRotated() => WebhookSigningSecretRotated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebhookSigningSecretRotated' but the value was {ToString()}.");

        /// <summary>
        /// A webhook signing secret was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? WebhookSigningSecretDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? WebhookSigningSecretDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebhookSigningSecretDeleted))]
#endif
        public bool IsWebhookSigningSecretDeleted => WebhookSigningSecretDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebhookSigningSecretDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? value)
        {
            value = WebhookSigningSecretDeleted;
            return IsWebhookSigningSecretDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1 PickWebhookSigningSecretDeleted() => WebhookSigningSecretDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebhookSigningSecretDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A user's organization role was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventUserRoleUpdatedV1? UserRoleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventUserRoleUpdatedV1? UserRoleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserRoleUpdated))]
#endif
        public bool IsUserRoleUpdated => UserRoleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserRoleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventUserRoleUpdatedV1? value)
        {
            value = UserRoleUpdated;
            return IsUserRoleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserRoleUpdatedV1 PickUserRoleUpdated() => UserRoleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserRoleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A user's team role was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? UserTeamRoleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? UserTeamRoleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserTeamRoleUpdated))]
#endif
        public bool IsUserTeamRoleUpdated => UserTeamRoleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserTeamRoleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? value)
        {
            value = UserTeamRoleUpdated;
            return IsUserTeamRoleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserTeamRoleUpdatedV1 PickUserTeamRoleUpdated() => UserTeamRoleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserTeamRoleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A user was removed from a team.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventUserRemovedFromTeamV1? UserRemovedFromTeam { get; init; }
#else
        public global::Baseten.AuditLogEventUserRemovedFromTeamV1? UserRemovedFromTeam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserRemovedFromTeam))]
#endif
        public bool IsUserRemovedFromTeam => UserRemovedFromTeam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserRemovedFromTeam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventUserRemovedFromTeamV1? value)
        {
            value = UserRemovedFromTeam;
            return IsUserRemovedFromTeam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserRemovedFromTeamV1 PickUserRemovedFromTeam() => UserRemovedFromTeam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserRemovedFromTeam' but the value was {ToString()}.");

        /// <summary>
        /// A user was removed from the organization.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventUserRemovedV1? UserRemoved { get; init; }
#else
        public global::Baseten.AuditLogEventUserRemovedV1? UserRemoved { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserRemoved))]
#endif
        public bool IsUserRemoved => UserRemoved != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserRemoved(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventUserRemovedV1? value)
        {
            value = UserRemoved;
            return IsUserRemoved;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventUserRemovedV1 PickUserRemoved() => UserRemoved is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserRemoved' but the value was {ToString()}.");

        /// <summary>
        /// A pending invitation's organization role was changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? InvitedUserRoleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? InvitedUserRoleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InvitedUserRoleUpdated))]
#endif
        public bool IsInvitedUserRoleUpdated => InvitedUserRoleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInvitedUserRoleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? value)
        {
            value = InvitedUserRoleUpdated;
            return IsInvitedUserRoleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1 PickInvitedUserRoleUpdated() => InvitedUserRoleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InvitedUserRoleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A pending invitation was added to a team, or its team role was changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? InvitedUserTeamRoleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? InvitedUserTeamRoleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InvitedUserTeamRoleUpdated))]
#endif
        public bool IsInvitedUserTeamRoleUpdated => InvitedUserTeamRoleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInvitedUserTeamRoleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? value)
        {
            value = InvitedUserTeamRoleUpdated;
            return IsInvitedUserTeamRoleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1 PickInvitedUserTeamRoleUpdated() => InvitedUserTeamRoleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InvitedUserTeamRoleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A pending invitation was removed from a team.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? InvitedUserRemovedFromTeam { get; init; }
#else
        public global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? InvitedUserRemovedFromTeam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InvitedUserRemovedFromTeam))]
#endif
        public bool IsInvitedUserRemovedFromTeam => InvitedUserRemovedFromTeam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInvitedUserRemovedFromTeam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? value)
        {
            value = InvitedUserRemovedFromTeam;
            return IsInvitedUserRemovedFromTeam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1 PickInvitedUserRemovedFromTeam() => InvitedUserRemovedFromTeam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InvitedUserRemovedFromTeam' but the value was {ToString()}.");

        /// <summary>
        /// A pending invitation was revoked.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventInvitedUserRemovedV1? InvitedUserRemoved { get; init; }
#else
        public global::Baseten.AuditLogEventInvitedUserRemovedV1? InvitedUserRemoved { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InvitedUserRemoved))]
#endif
        public bool IsInvitedUserRemoved => InvitedUserRemoved != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInvitedUserRemoved(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventInvitedUserRemovedV1? value)
        {
            value = InvitedUserRemoved;
            return IsInvitedUserRemoved;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventInvitedUserRemovedV1 PickInvitedUserRemoved() => InvitedUserRemoved is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InvitedUserRemoved' but the value was {ToString()}.");

        /// <summary>
        /// A team was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTeamCreatedV1? TeamCreated { get; init; }
#else
        public global::Baseten.AuditLogEventTeamCreatedV1? TeamCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TeamCreated))]
#endif
        public bool IsTeamCreated => TeamCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTeamCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTeamCreatedV1? value)
        {
            value = TeamCreated;
            return IsTeamCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamCreatedV1 PickTeamCreated() => TeamCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TeamCreated' but the value was {ToString()}.");

        /// <summary>
        /// A team was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTeamUpdatedV1? TeamUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTeamUpdatedV1? TeamUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TeamUpdated))]
#endif
        public bool IsTeamUpdated => TeamUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTeamUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTeamUpdatedV1? value)
        {
            value = TeamUpdated;
            return IsTeamUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamUpdatedV1 PickTeamUpdated() => TeamUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TeamUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A team was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTeamDeletedV1? TeamDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventTeamDeletedV1? TeamDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TeamDeleted))]
#endif
        public bool IsTeamDeleted => TeamDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTeamDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTeamDeletedV1? value)
        {
            value = TeamDeleted;
            return IsTeamDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamDeletedV1 PickTeamDeleted() => TeamDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TeamDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A directory group's role was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? DirectoryGroupRoleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? DirectoryGroupRoleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(DirectoryGroupRoleUpdated))]
#endif
        public bool IsDirectoryGroupRoleUpdated => DirectoryGroupRoleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDirectoryGroupRoleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? value)
        {
            value = DirectoryGroupRoleUpdated;
            return IsDirectoryGroupRoleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1 PickDirectoryGroupRoleUpdated() => DirectoryGroupRoleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'DirectoryGroupRoleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// Group-based admin enforcement was enabled for the organization.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? RequireGroupBasedAdminsEnabled { get; init; }
#else
        public global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? RequireGroupBasedAdminsEnabled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RequireGroupBasedAdminsEnabled))]
#endif
        public bool IsRequireGroupBasedAdminsEnabled => RequireGroupBasedAdminsEnabled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRequireGroupBasedAdminsEnabled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? value)
        {
            value = RequireGroupBasedAdminsEnabled;
            return IsRequireGroupBasedAdminsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1 PickRequireGroupBasedAdminsEnabled() => RequireGroupBasedAdminsEnabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RequireGroupBasedAdminsEnabled' but the value was {ToString()}.");

        /// <summary>
        /// A model environment was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventEnvironmentCreatedV1? EnvironmentCreated { get; init; }
#else
        public global::Baseten.AuditLogEventEnvironmentCreatedV1? EnvironmentCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EnvironmentCreated))]
#endif
        public bool IsEnvironmentCreated => EnvironmentCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnvironmentCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventEnvironmentCreatedV1? value)
        {
            value = EnvironmentCreated;
            return IsEnvironmentCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentCreatedV1 PickEnvironmentCreated() => EnvironmentCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EnvironmentCreated' but the value was {ToString()}.");

        /// <summary>
        /// A model environment's settings were updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventEnvironmentUpdatedV1? EnvironmentUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventEnvironmentUpdatedV1? EnvironmentUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EnvironmentUpdated))]
#endif
        public bool IsEnvironmentUpdated => EnvironmentUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnvironmentUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventEnvironmentUpdatedV1? value)
        {
            value = EnvironmentUpdated;
            return IsEnvironmentUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentUpdatedV1 PickEnvironmentUpdated() => EnvironmentUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EnvironmentUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A model environment was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventEnvironmentDeletedV1? EnvironmentDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventEnvironmentDeletedV1? EnvironmentDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EnvironmentDeleted))]
#endif
        public bool IsEnvironmentDeleted => EnvironmentDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnvironmentDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventEnvironmentDeletedV1? value)
        {
            value = EnvironmentDeleted;
            return IsEnvironmentDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventEnvironmentDeletedV1 PickEnvironmentDeleted() => EnvironmentDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EnvironmentDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A replica of a model deployment was terminated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventReplicaTerminatedV1? ReplicaTerminated { get; init; }
#else
        public global::Baseten.AuditLogEventReplicaTerminatedV1? ReplicaTerminated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ReplicaTerminated))]
#endif
        public bool IsReplicaTerminated => ReplicaTerminated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReplicaTerminated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventReplicaTerminatedV1? value)
        {
            value = ReplicaTerminated;
            return IsReplicaTerminated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventReplicaTerminatedV1 PickReplicaTerminated() => ReplicaTerminated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ReplicaTerminated' but the value was {ToString()}.");

        /// <summary>
        /// A user-initiated promotion control signal was sent to a rolling promotion.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventModelPromotionControlActionV1? ModelPromotionControlAction { get; init; }
#else
        public global::Baseten.AuditLogEventModelPromotionControlActionV1? ModelPromotionControlAction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelPromotionControlAction))]
#endif
        public bool IsModelPromotionControlAction => ModelPromotionControlAction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelPromotionControlAction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventModelPromotionControlActionV1? value)
        {
            value = ModelPromotionControlAction;
            return IsModelPromotionControlAction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventModelPromotionControlActionV1 PickModelPromotionControlAction() => ModelPromotionControlAction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelPromotionControlAction' but the value was {ToString()}.");

        /// <summary>
        /// An SSH certificate was signed for a workload.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventSshCertificateSignedV1? SshCertificateSigned { get; init; }
#else
        public global::Baseten.AuditLogEventSshCertificateSignedV1? SshCertificateSigned { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SshCertificateSigned))]
#endif
        public bool IsSshCertificateSigned => SshCertificateSigned != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSshCertificateSigned(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventSshCertificateSignedV1? value)
        {
            value = SshCertificateSigned;
            return IsSshCertificateSigned;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventSshCertificateSignedV1 PickSshCertificateSigned() => SshCertificateSigned is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SshCertificateSigned' but the value was {ToString()}.");

        /// <summary>
        /// A volume was deleted, tombstoning every version it still held.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeDeletedV1? VolumeDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeDeletedV1? VolumeDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeDeleted))]
#endif
        public bool IsVolumeDeleted => VolumeDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeDeletedV1? value)
        {
            value = VolumeDeleted;
            return IsVolumeDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeDeletedV1 PickVolumeDeleted() => VolumeDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeDeleted' but the value was {ToString()}.");

        /// <summary>
        /// One version of a volume was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeVersionDeletedV1? VolumeVersionDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeVersionDeletedV1? VolumeVersionDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeVersionDeleted))]
#endif
        public bool IsVolumeVersionDeleted => VolumeVersionDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeVersionDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeVersionDeletedV1? value)
        {
            value = VolumeVersionDeleted;
            return IsVolumeVersionDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeVersionDeletedV1 PickVolumeVersionDeleted() => VolumeVersionDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeVersionDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A deleted version of a volume was restored.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeVersionRestoredV1? VolumeVersionRestored { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeVersionRestoredV1? VolumeVersionRestored { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeVersionRestored))]
#endif
        public bool IsVolumeVersionRestored => VolumeVersionRestored != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeVersionRestored(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeVersionRestoredV1? value)
        {
            value = VolumeVersionRestored;
            return IsVolumeVersionRestored;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeVersionRestoredV1 PickVolumeVersionRestored() => VolumeVersionRestored is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeVersionRestored' but the value was {ToString()}.");

        /// <summary>
        /// A volume tag was set on a version.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeTagSetV1? VolumeTagSet { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeTagSetV1? VolumeTagSet { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeTagSet))]
#endif
        public bool IsVolumeTagSet => VolumeTagSet != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeTagSet(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeTagSetV1? value)
        {
            value = VolumeTagSet;
            return IsVolumeTagSet;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeTagSetV1 PickVolumeTagSet() => VolumeTagSet is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeTagSet' but the value was {ToString()}.");

        /// <summary>
        /// Deleting a volume tag succeeded. `deleted` is false if the tag was already absent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeTagDeletedV1? VolumeTagDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeTagDeletedV1? VolumeTagDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeTagDeleted))]
#endif
        public bool IsVolumeTagDeleted => VolumeTagDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeTagDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeTagDeletedV1? value)
        {
            value = VolumeTagDeleted;
            return IsVolumeTagDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeTagDeletedV1 PickVolumeTagDeleted() => VolumeTagDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeTagDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A volume's settings were updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeUpdatedV1? VolumeUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeUpdatedV1? VolumeUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeUpdated))]
#endif
        public bool IsVolumeUpdated => VolumeUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeUpdatedV1? value)
        {
            value = VolumeUpdated;
            return IsVolumeUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeUpdatedV1 PickVolumeUpdated() => VolumeUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A volume sync was started into a volume.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeSyncCreatedV1? VolumeSyncCreated { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeSyncCreatedV1? VolumeSyncCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeSyncCreated))]
#endif
        public bool IsVolumeSyncCreated => VolumeSyncCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeSyncCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeSyncCreatedV1? value)
        {
            value = VolumeSyncCreated;
            return IsVolumeSyncCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeSyncCreatedV1 PickVolumeSyncCreated() => VolumeSyncCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeSyncCreated' but the value was {ToString()}.");

        /// <summary>
        /// A volume sync was canceled.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventVolumeSyncCanceledV1? VolumeSyncCanceled { get; init; }
#else
        public global::Baseten.AuditLogEventVolumeSyncCanceledV1? VolumeSyncCanceled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VolumeSyncCanceled))]
#endif
        public bool IsVolumeSyncCanceled => VolumeSyncCanceled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVolumeSyncCanceled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventVolumeSyncCanceledV1? value)
        {
            value = VolumeSyncCanceled;
            return IsVolumeSyncCanceled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventVolumeSyncCanceledV1 PickVolumeSyncCanceled() => VolumeSyncCanceled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VolumeSyncCanceled' but the value was {ToString()}.");

        /// <summary>
        /// A training project was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingProjectCreatedV1? TrainingProjectCreated { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingProjectCreatedV1? TrainingProjectCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingProjectCreated))]
#endif
        public bool IsTrainingProjectCreated => TrainingProjectCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingProjectCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingProjectCreatedV1? value)
        {
            value = TrainingProjectCreated;
            return IsTrainingProjectCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingProjectCreatedV1 PickTrainingProjectCreated() => TrainingProjectCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingProjectCreated' but the value was {ToString()}.");

        /// <summary>
        /// A training project and all of its jobs were deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingProjectDeletedV1? TrainingProjectDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingProjectDeletedV1? TrainingProjectDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingProjectDeleted))]
#endif
        public bool IsTrainingProjectDeleted => TrainingProjectDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingProjectDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingProjectDeletedV1? value)
        {
            value = TrainingProjectDeleted;
            return IsTrainingProjectDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingProjectDeletedV1 PickTrainingProjectDeleted() => TrainingProjectDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingProjectDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A training job was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobCreatedV1? TrainingJobCreated { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobCreatedV1? TrainingJobCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobCreated))]
#endif
        public bool IsTrainingJobCreated => TrainingJobCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobCreatedV1? value)
        {
            value = TrainingJobCreated;
            return IsTrainingJobCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobCreatedV1 PickTrainingJobCreated() => TrainingJobCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobCreated' but the value was {ToString()}.");

        /// <summary>
        /// A training job was stopped.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobStoppedV1? TrainingJobStopped { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobStoppedV1? TrainingJobStopped { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobStopped))]
#endif
        public bool IsTrainingJobStopped => TrainingJobStopped != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobStopped(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobStoppedV1? value)
        {
            value = TrainingJobStopped;
            return IsTrainingJobStopped;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobStoppedV1 PickTrainingJobStopped() => TrainingJobStopped is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobStopped' but the value was {ToString()}.");

        /// <summary>
        /// A training job was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobDeletedV1? TrainingJobDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobDeletedV1? TrainingJobDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobDeleted))]
#endif
        public bool IsTrainingJobDeleted => TrainingJobDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobDeletedV1? value)
        {
            value = TrainingJobDeleted;
            return IsTrainingJobDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobDeletedV1 PickTrainingJobDeleted() => TrainingJobDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A training job's name, queue priority or capacity type was changed. Each setting is<br/>
        /// given after and before the change.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobUpdatedV1? TrainingJobUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobUpdatedV1? TrainingJobUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobUpdated))]
#endif
        public bool IsTrainingJobUpdated => TrainingJobUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobUpdatedV1? value)
        {
            value = TrainingJobUpdated;
            return IsTrainingJobUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobUpdatedV1 PickTrainingJobUpdated() => TrainingJobUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobUpdated' but the value was {ToString()}.");

        /// <summary>
        /// Download links were issued for a training job's uploaded files. The links are not kept.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? TrainingJobArtifactsDownloaded { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? TrainingJobArtifactsDownloaded { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobArtifactsDownloaded))]
#endif
        public bool IsTrainingJobArtifactsDownloaded => TrainingJobArtifactsDownloaded != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobArtifactsDownloaded(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? value)
        {
            value = TrainingJobArtifactsDownloaded;
            return IsTrainingJobArtifactsDownloaded;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1 PickTrainingJobArtifactsDownloaded() => TrainingJobArtifactsDownloaded is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobArtifactsDownloaded' but the value was {ToString()}.");

        /// <summary>
        /// Someone signed in to a VS Code or Cursor interactive session on a training job node.<br/>
        /// Baseten records it when the node reports the sign-in, so the actor is Baseten; the person<br/>
        /// signed in through auth_provider. SSH sign-ins don't produce this event.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? TrainingJobInteractiveSessionStarted { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? TrainingJobInteractiveSessionStarted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobInteractiveSessionStarted))]
#endif
        public bool IsTrainingJobInteractiveSessionStarted => TrainingJobInteractiveSessionStarted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobInteractiveSessionStarted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? value)
        {
            value = TrainingJobInteractiveSessionStarted;
            return IsTrainingJobInteractiveSessionStarted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1 PickTrainingJobInteractiveSessionStarted() => TrainingJobInteractiveSessionStarted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobInteractiveSessionStarted' but the value was {ToString()}.");

        /// <summary>
        /// A training job checkpoint's TTL was set or removed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? TrainingJobCheckpointTtlUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? TrainingJobCheckpointTtlUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobCheckpointTtlUpdated))]
#endif
        public bool IsTrainingJobCheckpointTtlUpdated => TrainingJobCheckpointTtlUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobCheckpointTtlUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? value)
        {
            value = TrainingJobCheckpointTtlUpdated;
            return IsTrainingJobCheckpointTtlUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1 PickTrainingJobCheckpointTtlUpdated() => TrainingJobCheckpointTtlUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobCheckpointTtlUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A Loops checkpoint's TTL was set or removed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? LoopsCheckpointTtlUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? LoopsCheckpointTtlUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsCheckpointTtlUpdated))]
#endif
        public bool IsLoopsCheckpointTtlUpdated => LoopsCheckpointTtlUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsCheckpointTtlUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? value)
        {
            value = LoopsCheckpointTtlUpdated;
            return IsLoopsCheckpointTtlUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1 PickLoopsCheckpointTtlUpdated() => LoopsCheckpointTtlUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsCheckpointTtlUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A training job checkpoint was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? TrainingJobCheckpointDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? TrainingJobCheckpointDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobCheckpointDeleted))]
#endif
        public bool IsTrainingJobCheckpointDeleted => TrainingJobCheckpointDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobCheckpointDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? value)
        {
            value = TrainingJobCheckpointDeleted;
            return IsTrainingJobCheckpointDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1 PickTrainingJobCheckpointDeleted() => TrainingJobCheckpointDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobCheckpointDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A Loops checkpoint was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? LoopsCheckpointDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? LoopsCheckpointDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsCheckpointDeleted))]
#endif
        public bool IsLoopsCheckpointDeleted => LoopsCheckpointDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsCheckpointDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? value)
        {
            value = LoopsCheckpointDeleted;
            return IsLoopsCheckpointDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsCheckpointDeletedV1 PickLoopsCheckpointDeleted() => LoopsCheckpointDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsCheckpointDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A training job checkpoint was deployed to a model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? TrainingJobCheckpointDeployed { get; init; }
#else
        public global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? TrainingJobCheckpointDeployed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrainingJobCheckpointDeployed))]
#endif
        public bool IsTrainingJobCheckpointDeployed => TrainingJobCheckpointDeployed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrainingJobCheckpointDeployed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? value)
        {
            value = TrainingJobCheckpointDeployed;
            return IsTrainingJobCheckpointDeployed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1 PickTrainingJobCheckpointDeployed() => TrainingJobCheckpointDeployed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrainingJobCheckpointDeployed' but the value was {ToString()}.");

        /// <summary>
        /// A Loops checkpoint was deployed to a model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? LoopsCheckpointDeployed { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? LoopsCheckpointDeployed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsCheckpointDeployed))]
#endif
        public bool IsLoopsCheckpointDeployed => LoopsCheckpointDeployed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsCheckpointDeployed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? value)
        {
            value = LoopsCheckpointDeployed;
            return IsLoopsCheckpointDeployed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsCheckpointDeployedV1 PickLoopsCheckpointDeployed() => LoopsCheckpointDeployed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsCheckpointDeployed' but the value was {ToString()}.");

        /// <summary>
        /// A Loops run was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsRunCreatedV1? LoopsRunCreated { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsRunCreatedV1? LoopsRunCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsRunCreated))]
#endif
        public bool IsLoopsRunCreated => LoopsRunCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsRunCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsRunCreatedV1? value)
        {
            value = LoopsRunCreated;
            return IsLoopsRunCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsRunCreatedV1 PickLoopsRunCreated() => LoopsRunCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsRunCreated' but the value was {ToString()}.");

        /// <summary>
        /// A Loops run was deactivated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsRunDeactivatedV1? LoopsRunDeactivated { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsRunDeactivatedV1? LoopsRunDeactivated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsRunDeactivated))]
#endif
        public bool IsLoopsRunDeactivated => LoopsRunDeactivated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsRunDeactivated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsRunDeactivatedV1? value)
        {
            value = LoopsRunDeactivated;
            return IsLoopsRunDeactivated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsRunDeactivatedV1 PickLoopsRunDeactivated() => LoopsRunDeactivated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsRunDeactivated' but the value was {ToString()}.");

        /// <summary>
        /// A Loops sampler was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsSamplerCreatedV1? LoopsSamplerCreated { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsSamplerCreatedV1? LoopsSamplerCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsSamplerCreated))]
#endif
        public bool IsLoopsSamplerCreated => LoopsSamplerCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsSamplerCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsSamplerCreatedV1? value)
        {
            value = LoopsSamplerCreated;
            return IsLoopsSamplerCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsSamplerCreatedV1 PickLoopsSamplerCreated() => LoopsSamplerCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsSamplerCreated' but the value was {ToString()}.");

        /// <summary>
        /// A Loops sampler was deactivated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? LoopsSamplerDeactivated { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? LoopsSamplerDeactivated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsSamplerDeactivated))]
#endif
        public bool IsLoopsSamplerDeactivated => LoopsSamplerDeactivated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsSamplerDeactivated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? value)
        {
            value = LoopsSamplerDeactivated;
            return IsLoopsSamplerDeactivated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1 PickLoopsSamplerDeactivated() => LoopsSamplerDeactivated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsSamplerDeactivated' but the value was {ToString()}.");

        /// <summary>
        /// A Loops run was renamed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsRunRenamedV1? LoopsRunRenamed { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsRunRenamedV1? LoopsRunRenamed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsRunRenamed))]
#endif
        public bool IsLoopsRunRenamed => LoopsRunRenamed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsRunRenamed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsRunRenamedV1? value)
        {
            value = LoopsRunRenamed;
            return IsLoopsRunRenamed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsRunRenamedV1 PickLoopsRunRenamed() => LoopsRunRenamed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsRunRenamed' but the value was {ToString()}.");

        /// <summary>
        /// A Loops run was deleted, with its checkpoints that nothing still used.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventLoopsRunDeletedV1? LoopsRunDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventLoopsRunDeletedV1? LoopsRunDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(LoopsRunDeleted))]
#endif
        public bool IsLoopsRunDeleted => LoopsRunDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLoopsRunDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventLoopsRunDeletedV1? value)
        {
            value = LoopsRunDeleted;
            return IsLoopsRunDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventLoopsRunDeletedV1 PickLoopsRunDeleted() => LoopsRunDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'LoopsRunDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A team's limit on GPUs of one type for training jobs was set, changed or removed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? TeamTrainingGpuCapacityUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? TeamTrainingGpuCapacityUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TeamTrainingGpuCapacityUpdated))]
#endif
        public bool IsTeamTrainingGpuCapacityUpdated => TeamTrainingGpuCapacityUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTeamTrainingGpuCapacityUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? value)
        {
            value = TeamTrainingGpuCapacityUpdated;
            return IsTeamTrainingGpuCapacityUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1 PickTeamTrainingGpuCapacityUpdated() => TeamTrainingGpuCapacityUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TeamTrainingGpuCapacityUpdated' but the value was {ToString()}.");

        /// <summary>
        /// The organization's checkpoint TTL default or maximum was changed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? OrganizationCheckpointTtlPolicyUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? OrganizationCheckpointTtlPolicyUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationCheckpointTtlPolicyUpdated))]
#endif
        public bool IsOrganizationCheckpointTtlPolicyUpdated => OrganizationCheckpointTtlPolicyUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationCheckpointTtlPolicyUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? value)
        {
            value = OrganizationCheckpointTtlPolicyUpdated;
            return IsOrganizationCheckpointTtlPolicyUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1 PickOrganizationCheckpointTtlPolicyUpdated() => OrganizationCheckpointTtlPolicyUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationCheckpointTtlPolicyUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A telemetry export configuration was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTelemetryExportCreatedV1? TelemetryExportCreated { get; init; }
#else
        public global::Baseten.AuditLogEventTelemetryExportCreatedV1? TelemetryExportCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TelemetryExportCreated))]
#endif
        public bool IsTelemetryExportCreated => TelemetryExportCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTelemetryExportCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTelemetryExportCreatedV1? value)
        {
            value = TelemetryExportCreated;
            return IsTelemetryExportCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportCreatedV1 PickTelemetryExportCreated() => TelemetryExportCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TelemetryExportCreated' but the value was {ToString()}.");

        /// <summary>
        /// A telemetry export configuration was updated. `enabled` is the new value when this update<br/>
        /// paused or resumed exporting and null when only the endpoint, protocol, headers, or credential<br/>
        /// changed; a pause whose actor is the Baseten system was Baseten's own.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTelemetryExportUpdatedV1? TelemetryExportUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTelemetryExportUpdatedV1? TelemetryExportUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TelemetryExportUpdated))]
#endif
        public bool IsTelemetryExportUpdated => TelemetryExportUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTelemetryExportUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTelemetryExportUpdatedV1? value)
        {
            value = TelemetryExportUpdated;
            return IsTelemetryExportUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportUpdatedV1 PickTelemetryExportUpdated() => TelemetryExportUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TelemetryExportUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A telemetry export configuration was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTelemetryExportDeletedV1? TelemetryExportDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventTelemetryExportDeletedV1? TelemetryExportDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TelemetryExportDeleted))]
#endif
        public bool IsTelemetryExportDeleted => TelemetryExportDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTelemetryExportDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTelemetryExportDeletedV1? value)
        {
            value = TelemetryExportDeleted;
            return IsTelemetryExportDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTelemetryExportDeletedV1 PickTelemetryExportDeleted() => TelemetryExportDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TelemetryExportDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A service account was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventServiceAccountCreatedV1? ServiceAccountCreated { get; init; }
#else
        public global::Baseten.AuditLogEventServiceAccountCreatedV1? ServiceAccountCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServiceAccountCreated))]
#endif
        public bool IsServiceAccountCreated => ServiceAccountCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServiceAccountCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventServiceAccountCreatedV1? value)
        {
            value = ServiceAccountCreated;
            return IsServiceAccountCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountCreatedV1 PickServiceAccountCreated() => ServiceAccountCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceAccountCreated' but the value was {ToString()}.");

        /// <summary>
        /// A service account was updated. Disabling or enabling it is a change to `disabled`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventServiceAccountUpdatedV1? ServiceAccountUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventServiceAccountUpdatedV1? ServiceAccountUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServiceAccountUpdated))]
#endif
        public bool IsServiceAccountUpdated => ServiceAccountUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServiceAccountUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventServiceAccountUpdatedV1? value)
        {
            value = ServiceAccountUpdated;
            return IsServiceAccountUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountUpdatedV1 PickServiceAccountUpdated() => ServiceAccountUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceAccountUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A service account was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventServiceAccountDeletedV1? ServiceAccountDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventServiceAccountDeletedV1? ServiceAccountDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServiceAccountDeleted))]
#endif
        public bool IsServiceAccountDeleted => ServiceAccountDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServiceAccountDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventServiceAccountDeletedV1? value)
        {
            value = ServiceAccountDeleted;
            return IsServiceAccountDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventServiceAccountDeletedV1 PickServiceAccountDeleted() => ServiceAccountDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceAccountDeleted' but the value was {ToString()}.");

        /// <summary>
        /// An identity provider was added.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventIdentityProviderCreatedV1? IdentityProviderCreated { get; init; }
#else
        public global::Baseten.AuditLogEventIdentityProviderCreatedV1? IdentityProviderCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IdentityProviderCreated))]
#endif
        public bool IsIdentityProviderCreated => IdentityProviderCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIdentityProviderCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventIdentityProviderCreatedV1? value)
        {
            value = IdentityProviderCreated;
            return IsIdentityProviderCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventIdentityProviderCreatedV1 PickIdentityProviderCreated() => IdentityProviderCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IdentityProviderCreated' but the value was {ToString()}.");

        /// <summary>
        /// An identity provider was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventIdentityProviderUpdatedV1? IdentityProviderUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventIdentityProviderUpdatedV1? IdentityProviderUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IdentityProviderUpdated))]
#endif
        public bool IsIdentityProviderUpdated => IdentityProviderUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIdentityProviderUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventIdentityProviderUpdatedV1? value)
        {
            value = IdentityProviderUpdated;
            return IsIdentityProviderUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventIdentityProviderUpdatedV1 PickIdentityProviderUpdated() => IdentityProviderUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IdentityProviderUpdated' but the value was {ToString()}.");

        /// <summary>
        /// An identity provider was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventIdentityProviderDeletedV1? IdentityProviderDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventIdentityProviderDeletedV1? IdentityProviderDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IdentityProviderDeleted))]
#endif
        public bool IsIdentityProviderDeleted => IdentityProviderDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIdentityProviderDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventIdentityProviderDeletedV1? value)
        {
            value = IdentityProviderDeleted;
            return IsIdentityProviderDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventIdentityProviderDeletedV1 PickIdentityProviderDeleted() => IdentityProviderDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IdentityProviderDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A trust rule was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrustRuleCreatedV1? TrustRuleCreated { get; init; }
#else
        public global::Baseten.AuditLogEventTrustRuleCreatedV1? TrustRuleCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrustRuleCreated))]
#endif
        public bool IsTrustRuleCreated => TrustRuleCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrustRuleCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrustRuleCreatedV1? value)
        {
            value = TrustRuleCreated;
            return IsTrustRuleCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrustRuleCreatedV1 PickTrustRuleCreated() => TrustRuleCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrustRuleCreated' but the value was {ToString()}.");

        /// <summary>
        /// A trust rule was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrustRuleUpdatedV1? TrustRuleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventTrustRuleUpdatedV1? TrustRuleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrustRuleUpdated))]
#endif
        public bool IsTrustRuleUpdated => TrustRuleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrustRuleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrustRuleUpdatedV1? value)
        {
            value = TrustRuleUpdated;
            return IsTrustRuleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrustRuleUpdatedV1 PickTrustRuleUpdated() => TrustRuleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrustRuleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A trust rule was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventTrustRuleDeletedV1? TrustRuleDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventTrustRuleDeletedV1? TrustRuleDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrustRuleDeleted))]
#endif
        public bool IsTrustRuleDeleted => TrustRuleDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrustRuleDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventTrustRuleDeletedV1? value)
        {
            value = TrustRuleDeleted;
            return IsTrustRuleDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventTrustRuleDeletedV1 PickTrustRuleDeleted() => TrustRuleDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrustRuleDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A custom role was created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventCustomRoleCreatedV1? CustomRoleCreated { get; init; }
#else
        public global::Baseten.AuditLogEventCustomRoleCreatedV1? CustomRoleCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomRoleCreated))]
#endif
        public bool IsCustomRoleCreated => CustomRoleCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomRoleCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventCustomRoleCreatedV1? value)
        {
            value = CustomRoleCreated;
            return IsCustomRoleCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomRoleCreatedV1 PickCustomRoleCreated() => CustomRoleCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomRoleCreated' but the value was {ToString()}.");

        /// <summary>
        /// A custom role was updated.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventCustomRoleUpdatedV1? CustomRoleUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventCustomRoleUpdatedV1? CustomRoleUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomRoleUpdated))]
#endif
        public bool IsCustomRoleUpdated => CustomRoleUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomRoleUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventCustomRoleUpdatedV1? value)
        {
            value = CustomRoleUpdated;
            return IsCustomRoleUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomRoleUpdatedV1 PickCustomRoleUpdated() => CustomRoleUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomRoleUpdated' but the value was {ToString()}.");

        /// <summary>
        /// A custom role was deleted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventCustomRoleDeletedV1? CustomRoleDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventCustomRoleDeletedV1? CustomRoleDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomRoleDeleted))]
#endif
        public bool IsCustomRoleDeleted => CustomRoleDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomRoleDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventCustomRoleDeletedV1? value)
        {
            value = CustomRoleDeleted;
            return IsCustomRoleDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventCustomRoleDeletedV1 PickCustomRoleDeleted() => CustomRoleDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomRoleDeleted' but the value was {ToString()}.");

        /// <summary>
        /// A role was assigned to a user or directory group.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventRoleAssignmentCreatedV1? RoleAssignmentCreated { get; init; }
#else
        public global::Baseten.AuditLogEventRoleAssignmentCreatedV1? RoleAssignmentCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RoleAssignmentCreated))]
#endif
        public bool IsRoleAssignmentCreated => RoleAssignmentCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRoleAssignmentCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventRoleAssignmentCreatedV1? value)
        {
            value = RoleAssignmentCreated;
            return IsRoleAssignmentCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRoleAssignmentCreatedV1 PickRoleAssignmentCreated() => RoleAssignmentCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RoleAssignmentCreated' but the value was {ToString()}.");

        /// <summary>
        /// A role assignment was removed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventRoleAssignmentDeletedV1? RoleAssignmentDeleted { get; init; }
#else
        public global::Baseten.AuditLogEventRoleAssignmentDeletedV1? RoleAssignmentDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RoleAssignmentDeleted))]
#endif
        public bool IsRoleAssignmentDeleted => RoleAssignmentDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRoleAssignmentDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventRoleAssignmentDeletedV1? value)
        {
            value = RoleAssignmentDeleted;
            return IsRoleAssignmentDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventRoleAssignmentDeletedV1 PickRoleAssignmentDeleted() => RoleAssignmentDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RoleAssignmentDeleted' but the value was {ToString()}.");

        /// <summary>
        /// An administrator changed whether team admins manage their team's custom roles.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? OrganizationAccessSettingsUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? OrganizationAccessSettingsUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationAccessSettingsUpdated))]
#endif
        public bool IsOrganizationAccessSettingsUpdated => OrganizationAccessSettingsUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationAccessSettingsUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? value)
        {
            value = OrganizationAccessSettingsUpdated;
            return IsOrganizationAccessSettingsUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1 PickOrganizationAccessSettingsUpdated() => OrganizationAccessSettingsUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationAccessSettingsUpdated' but the value was {ToString()}.");

        /// <summary>
        /// An administrator changed the roles new members start with.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? OrganizationDefaultRolesUpdated { get; init; }
#else
        public global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? OrganizationDefaultRolesUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationDefaultRolesUpdated))]
#endif
        public bool IsOrganizationDefaultRolesUpdated => OrganizationDefaultRolesUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationDefaultRolesUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? value)
        {
            value = OrganizationDefaultRolesUpdated;
            return IsOrganizationDefaultRolesUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1 PickOrganizationDefaultRolesUpdated() => OrganizationDefaultRolesUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationDefaultRolesUpdated' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeployedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeployedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeployedV1?(EventData @this) => @this.ModelDeployed;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeployedV1? value)
        {
            ModelDeployed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeployed(global::Baseten.AuditLogEventModelDeployedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentActivatedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentActivatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentActivatedV1?(EventData @this) => @this.ModelDeploymentActivated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentActivatedV1? value)
        {
            ModelDeploymentActivated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentActivated(global::Baseten.AuditLogEventModelDeploymentActivatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentDeactivatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentDeactivatedV1?(EventData @this) => @this.ModelDeploymentDeactivated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? value)
        {
            ModelDeploymentDeactivated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentDeactivated(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentRetriedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentRetriedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentRetriedV1?(EventData @this) => @this.ModelDeploymentRetried;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentRetriedV1? value)
        {
            ModelDeploymentRetried = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentRetried(global::Baseten.AuditLogEventModelDeploymentRetriedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentPromotedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentPromotedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentPromotedV1?(EventData @this) => @this.ModelDeploymentPromoted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentPromotedV1? value)
        {
            ModelDeploymentPromoted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentPromoted(global::Baseten.AuditLogEventModelDeploymentPromotedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1?(EventData @this) => @this.ModelDeploymentAutoscalingSettingsChanged;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? value)
        {
            ModelDeploymentAutoscalingSettingsChanged = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentAutoscalingSettingsChanged(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1?(EventData @this) => @this.ModelDeploymentRequestBackpressureSettingsChanged;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? value)
        {
            ModelDeploymentRequestBackpressureSettingsChanged = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentRequestBackpressureSettingsChanged(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1?(EventData @this) => @this.ModelDeploymentInstanceTypeChanged;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? value)
        {
            ModelDeploymentInstanceTypeChanged = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentInstanceTypeChanged(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeploymentDeletedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeploymentDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeploymentDeletedV1?(EventData @this) => @this.ModelDeploymentDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeploymentDeletedV1? value)
        {
            ModelDeploymentDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeploymentDeleted(global::Baseten.AuditLogEventModelDeploymentDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelDeletedV1 value) => new EventData((global::Baseten.AuditLogEventModelDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelDeletedV1?(EventData @this) => @this.ModelDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelDeletedV1? value)
        {
            ModelDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelDeleted(global::Baseten.AuditLogEventModelDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelRenamedV1 value) => new EventData((global::Baseten.AuditLogEventModelRenamedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelRenamedV1?(EventData @this) => @this.ModelRenamed;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelRenamedV1? value)
        {
            ModelRenamed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelRenamed(global::Baseten.AuditLogEventModelRenamedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainDeployedV1 value) => new EventData((global::Baseten.AuditLogEventChainDeployedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainDeployedV1?(EventData @this) => @this.ChainDeployed;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainDeployedV1? value)
        {
            ChainDeployed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainDeployed(global::Baseten.AuditLogEventChainDeployedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainDeploymentActivatedV1 value) => new EventData((global::Baseten.AuditLogEventChainDeploymentActivatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainDeploymentActivatedV1?(EventData @this) => @this.ChainDeploymentActivated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainDeploymentActivatedV1? value)
        {
            ChainDeploymentActivated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainDeploymentActivated(global::Baseten.AuditLogEventChainDeploymentActivatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1 value) => new EventData((global::Baseten.AuditLogEventChainDeploymentDeactivatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainDeploymentDeactivatedV1?(EventData @this) => @this.ChainDeploymentDeactivated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? value)
        {
            ChainDeploymentDeactivated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainDeploymentDeactivated(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainDeploymentPromotedV1 value) => new EventData((global::Baseten.AuditLogEventChainDeploymentPromotedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainDeploymentPromotedV1?(EventData @this) => @this.ChainDeploymentPromoted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainDeploymentPromotedV1? value)
        {
            ChainDeploymentPromoted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainDeploymentPromoted(global::Baseten.AuditLogEventChainDeploymentPromotedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1 value) => new EventData((global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1?(EventData @this) => @this.ChainletAutoscalingSettingsChanged;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? value)
        {
            ChainletAutoscalingSettingsChanged = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainletAutoscalingSettingsChanged(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1 value) => new EventData((global::Baseten.AuditLogEventChainletInstanceTypeChangedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainletInstanceTypeChangedV1?(EventData @this) => @this.ChainletInstanceTypeChanged;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? value)
        {
            ChainletInstanceTypeChanged = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainletInstanceTypeChanged(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainDeploymentDeletedV1 value) => new EventData((global::Baseten.AuditLogEventChainDeploymentDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainDeploymentDeletedV1?(EventData @this) => @this.ChainDeploymentDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainDeploymentDeletedV1? value)
        {
            ChainDeploymentDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainDeploymentDeleted(global::Baseten.AuditLogEventChainDeploymentDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainDeletedV1 value) => new EventData((global::Baseten.AuditLogEventChainDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainDeletedV1?(EventData @this) => @this.ChainDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainDeletedV1? value)
        {
            ChainDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainDeleted(global::Baseten.AuditLogEventChainDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainEnvironmentCreatedV1 value) => new EventData((global::Baseten.AuditLogEventChainEnvironmentCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainEnvironmentCreatedV1?(EventData @this) => @this.ChainEnvironmentCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainEnvironmentCreatedV1? value)
        {
            ChainEnvironmentCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainEnvironmentCreated(global::Baseten.AuditLogEventChainEnvironmentCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventChainEnvironmentUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventChainEnvironmentUpdatedV1?(EventData @this) => @this.ChainEnvironmentUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? value)
        {
            ChainEnvironmentUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromChainEnvironmentUpdated(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventSecretUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventSecretUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventSecretUpdatedV1?(EventData @this) => @this.SecretUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventSecretUpdatedV1? value)
        {
            SecretUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromSecretUpdated(global::Baseten.AuditLogEventSecretUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventSecretDeletedV1 value) => new EventData((global::Baseten.AuditLogEventSecretDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventSecretDeletedV1?(EventData @this) => @this.SecretDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventSecretDeletedV1? value)
        {
            SecretDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromSecretDeleted(global::Baseten.AuditLogEventSecretDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventApiKeyCreatedV1 value) => new EventData((global::Baseten.AuditLogEventApiKeyCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventApiKeyCreatedV1?(EventData @this) => @this.ApiKeyCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventApiKeyCreatedV1? value)
        {
            ApiKeyCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromApiKeyCreated(global::Baseten.AuditLogEventApiKeyCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventApiKeyDeletedV1 value) => new EventData((global::Baseten.AuditLogEventApiKeyDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventApiKeyDeletedV1?(EventData @this) => @this.ApiKeyDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventApiKeyDeletedV1? value)
        {
            ApiKeyDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromApiKeyDeleted(global::Baseten.AuditLogEventApiKeyDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1?(EventData @this) => @this.ApiKeyLifetimeLimitsUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? value)
        {
            ApiKeyLifetimeLimitsUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromApiKeyLifetimeLimitsUpdated(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1?(EventData @this) => @this.OrganizationApiKeySettingsUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? value)
        {
            OrganizationApiKeySettingsUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromOrganizationApiKeySettingsUpdated(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1?(EventData @this) => @this.OrganizationIpAllowlistUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? value)
        {
            OrganizationIpAllowlistUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromOrganizationIpAllowlistUpdated(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1?(EventData @this) => @this.TeamIpAllowlistUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? value)
        {
            TeamIpAllowlistUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTeamIpAllowlistUpdated(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGatewayEndpointCreatedV1 value) => new EventData((global::Baseten.AuditLogEventGatewayEndpointCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGatewayEndpointCreatedV1?(EventData @this) => @this.GatewayEndpointCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGatewayEndpointCreatedV1? value)
        {
            GatewayEndpointCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGatewayEndpointCreated(global::Baseten.AuditLogEventGatewayEndpointCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventGatewayEndpointUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGatewayEndpointUpdatedV1?(EventData @this) => @this.GatewayEndpointUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? value)
        {
            GatewayEndpointUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGatewayEndpointUpdated(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGatewayEndpointDeletedV1 value) => new EventData((global::Baseten.AuditLogEventGatewayEndpointDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGatewayEndpointDeletedV1?(EventData @this) => @this.GatewayEndpointDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGatewayEndpointDeletedV1? value)
        {
            GatewayEndpointDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGatewayEndpointDeleted(global::Baseten.AuditLogEventGatewayEndpointDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventProviderConnectionCreatedV1 value) => new EventData((global::Baseten.AuditLogEventProviderConnectionCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventProviderConnectionCreatedV1?(EventData @this) => @this.ProviderConnectionCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventProviderConnectionCreatedV1? value)
        {
            ProviderConnectionCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromProviderConnectionCreated(global::Baseten.AuditLogEventProviderConnectionCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventProviderConnectionUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventProviderConnectionUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventProviderConnectionUpdatedV1?(EventData @this) => @this.ProviderConnectionUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventProviderConnectionUpdatedV1? value)
        {
            ProviderConnectionUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromProviderConnectionUpdated(global::Baseten.AuditLogEventProviderConnectionUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventProviderConnectionDeletedV1 value) => new EventData((global::Baseten.AuditLogEventProviderConnectionDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventProviderConnectionDeletedV1?(EventData @this) => @this.ProviderConnectionDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventProviderConnectionDeletedV1? value)
        {
            ProviderConnectionDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromProviderConnectionDeleted(global::Baseten.AuditLogEventProviderConnectionDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGridMachineUserCreatedV1 value) => new EventData((global::Baseten.AuditLogEventGridMachineUserCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGridMachineUserCreatedV1?(EventData @this) => @this.GridMachineUserCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGridMachineUserCreatedV1? value)
        {
            GridMachineUserCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGridMachineUserCreated(global::Baseten.AuditLogEventGridMachineUserCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGridMachineUserUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventGridMachineUserUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGridMachineUserUpdatedV1?(EventData @this) => @this.GridMachineUserUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGridMachineUserUpdatedV1? value)
        {
            GridMachineUserUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGridMachineUserUpdated(global::Baseten.AuditLogEventGridMachineUserUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGridMachineUserDeletedV1 value) => new EventData((global::Baseten.AuditLogEventGridMachineUserDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGridMachineUserDeletedV1?(EventData @this) => @this.GridMachineUserDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGridMachineUserDeletedV1? value)
        {
            GridMachineUserDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGridMachineUserDeleted(global::Baseten.AuditLogEventGridMachineUserDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGridGuardrailCreatedV1 value) => new EventData((global::Baseten.AuditLogEventGridGuardrailCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGridGuardrailCreatedV1?(EventData @this) => @this.GridGuardrailCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGridGuardrailCreatedV1? value)
        {
            GridGuardrailCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGridGuardrailCreated(global::Baseten.AuditLogEventGridGuardrailCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGridGuardrailUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventGridGuardrailUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGridGuardrailUpdatedV1?(EventData @this) => @this.GridGuardrailUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGridGuardrailUpdatedV1? value)
        {
            GridGuardrailUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGridGuardrailUpdated(global::Baseten.AuditLogEventGridGuardrailUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventGridGuardrailDeletedV1 value) => new EventData((global::Baseten.AuditLogEventGridGuardrailDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventGridGuardrailDeletedV1?(EventData @this) => @this.GridGuardrailDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventGridGuardrailDeletedV1? value)
        {
            GridGuardrailDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromGridGuardrailDeleted(global::Baseten.AuditLogEventGridGuardrailDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventUserInvitedV1 value) => new EventData((global::Baseten.AuditLogEventUserInvitedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventUserInvitedV1?(EventData @this) => @this.UserInvited;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventUserInvitedV1? value)
        {
            UserInvited = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromUserInvited(global::Baseten.AuditLogEventUserInvitedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventUserJoinedOrganizationV1 value) => new EventData((global::Baseten.AuditLogEventUserJoinedOrganizationV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventUserJoinedOrganizationV1?(EventData @this) => @this.UserJoinedOrganization;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventUserJoinedOrganizationV1? value)
        {
            UserJoinedOrganization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromUserJoinedOrganization(global::Baseten.AuditLogEventUserJoinedOrganizationV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1 value) => new EventData((global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1?(EventData @this) => @this.WebhookSigningSecretCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? value)
        {
            WebhookSigningSecretCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromWebhookSigningSecretCreated(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1 value) => new EventData((global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1?(EventData @this) => @this.WebhookSigningSecretRotated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? value)
        {
            WebhookSigningSecretRotated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromWebhookSigningSecretRotated(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1 value) => new EventData((global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1?(EventData @this) => @this.WebhookSigningSecretDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? value)
        {
            WebhookSigningSecretDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromWebhookSigningSecretDeleted(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventUserRoleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventUserRoleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventUserRoleUpdatedV1?(EventData @this) => @this.UserRoleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventUserRoleUpdatedV1? value)
        {
            UserRoleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromUserRoleUpdated(global::Baseten.AuditLogEventUserRoleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventUserTeamRoleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventUserTeamRoleUpdatedV1?(EventData @this) => @this.UserTeamRoleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? value)
        {
            UserTeamRoleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromUserTeamRoleUpdated(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventUserRemovedFromTeamV1 value) => new EventData((global::Baseten.AuditLogEventUserRemovedFromTeamV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventUserRemovedFromTeamV1?(EventData @this) => @this.UserRemovedFromTeam;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventUserRemovedFromTeamV1? value)
        {
            UserRemovedFromTeam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromUserRemovedFromTeam(global::Baseten.AuditLogEventUserRemovedFromTeamV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventUserRemovedV1 value) => new EventData((global::Baseten.AuditLogEventUserRemovedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventUserRemovedV1?(EventData @this) => @this.UserRemoved;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventUserRemovedV1? value)
        {
            UserRemoved = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromUserRemoved(global::Baseten.AuditLogEventUserRemovedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1?(EventData @this) => @this.InvitedUserRoleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? value)
        {
            InvitedUserRoleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromInvitedUserRoleUpdated(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1?(EventData @this) => @this.InvitedUserTeamRoleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? value)
        {
            InvitedUserTeamRoleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromInvitedUserTeamRoleUpdated(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1 value) => new EventData((global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1?(EventData @this) => @this.InvitedUserRemovedFromTeam;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? value)
        {
            InvitedUserRemovedFromTeam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromInvitedUserRemovedFromTeam(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventInvitedUserRemovedV1 value) => new EventData((global::Baseten.AuditLogEventInvitedUserRemovedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventInvitedUserRemovedV1?(EventData @this) => @this.InvitedUserRemoved;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventInvitedUserRemovedV1? value)
        {
            InvitedUserRemoved = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromInvitedUserRemoved(global::Baseten.AuditLogEventInvitedUserRemovedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTeamCreatedV1 value) => new EventData((global::Baseten.AuditLogEventTeamCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTeamCreatedV1?(EventData @this) => @this.TeamCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTeamCreatedV1? value)
        {
            TeamCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTeamCreated(global::Baseten.AuditLogEventTeamCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTeamUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTeamUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTeamUpdatedV1?(EventData @this) => @this.TeamUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTeamUpdatedV1? value)
        {
            TeamUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTeamUpdated(global::Baseten.AuditLogEventTeamUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTeamDeletedV1 value) => new EventData((global::Baseten.AuditLogEventTeamDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTeamDeletedV1?(EventData @this) => @this.TeamDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTeamDeletedV1? value)
        {
            TeamDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTeamDeleted(global::Baseten.AuditLogEventTeamDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1?(EventData @this) => @this.DirectoryGroupRoleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? value)
        {
            DirectoryGroupRoleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromDirectoryGroupRoleUpdated(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1 value) => new EventData((global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1?(EventData @this) => @this.RequireGroupBasedAdminsEnabled;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? value)
        {
            RequireGroupBasedAdminsEnabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromRequireGroupBasedAdminsEnabled(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventEnvironmentCreatedV1 value) => new EventData((global::Baseten.AuditLogEventEnvironmentCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventEnvironmentCreatedV1?(EventData @this) => @this.EnvironmentCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventEnvironmentCreatedV1? value)
        {
            EnvironmentCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromEnvironmentCreated(global::Baseten.AuditLogEventEnvironmentCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventEnvironmentUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventEnvironmentUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventEnvironmentUpdatedV1?(EventData @this) => @this.EnvironmentUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventEnvironmentUpdatedV1? value)
        {
            EnvironmentUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromEnvironmentUpdated(global::Baseten.AuditLogEventEnvironmentUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventEnvironmentDeletedV1 value) => new EventData((global::Baseten.AuditLogEventEnvironmentDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventEnvironmentDeletedV1?(EventData @this) => @this.EnvironmentDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventEnvironmentDeletedV1? value)
        {
            EnvironmentDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromEnvironmentDeleted(global::Baseten.AuditLogEventEnvironmentDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventReplicaTerminatedV1 value) => new EventData((global::Baseten.AuditLogEventReplicaTerminatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventReplicaTerminatedV1?(EventData @this) => @this.ReplicaTerminated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventReplicaTerminatedV1? value)
        {
            ReplicaTerminated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromReplicaTerminated(global::Baseten.AuditLogEventReplicaTerminatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventModelPromotionControlActionV1 value) => new EventData((global::Baseten.AuditLogEventModelPromotionControlActionV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventModelPromotionControlActionV1?(EventData @this) => @this.ModelPromotionControlAction;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventModelPromotionControlActionV1? value)
        {
            ModelPromotionControlAction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromModelPromotionControlAction(global::Baseten.AuditLogEventModelPromotionControlActionV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventSshCertificateSignedV1 value) => new EventData((global::Baseten.AuditLogEventSshCertificateSignedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventSshCertificateSignedV1?(EventData @this) => @this.SshCertificateSigned;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventSshCertificateSignedV1? value)
        {
            SshCertificateSigned = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromSshCertificateSigned(global::Baseten.AuditLogEventSshCertificateSignedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeDeletedV1 value) => new EventData((global::Baseten.AuditLogEventVolumeDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeDeletedV1?(EventData @this) => @this.VolumeDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeDeletedV1? value)
        {
            VolumeDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeDeleted(global::Baseten.AuditLogEventVolumeDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeVersionDeletedV1 value) => new EventData((global::Baseten.AuditLogEventVolumeVersionDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeVersionDeletedV1?(EventData @this) => @this.VolumeVersionDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeVersionDeletedV1? value)
        {
            VolumeVersionDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeVersionDeleted(global::Baseten.AuditLogEventVolumeVersionDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeVersionRestoredV1 value) => new EventData((global::Baseten.AuditLogEventVolumeVersionRestoredV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeVersionRestoredV1?(EventData @this) => @this.VolumeVersionRestored;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeVersionRestoredV1? value)
        {
            VolumeVersionRestored = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeVersionRestored(global::Baseten.AuditLogEventVolumeVersionRestoredV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeTagSetV1 value) => new EventData((global::Baseten.AuditLogEventVolumeTagSetV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeTagSetV1?(EventData @this) => @this.VolumeTagSet;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeTagSetV1? value)
        {
            VolumeTagSet = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeTagSet(global::Baseten.AuditLogEventVolumeTagSetV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeTagDeletedV1 value) => new EventData((global::Baseten.AuditLogEventVolumeTagDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeTagDeletedV1?(EventData @this) => @this.VolumeTagDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeTagDeletedV1? value)
        {
            VolumeTagDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeTagDeleted(global::Baseten.AuditLogEventVolumeTagDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventVolumeUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeUpdatedV1?(EventData @this) => @this.VolumeUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeUpdatedV1? value)
        {
            VolumeUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeUpdated(global::Baseten.AuditLogEventVolumeUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeSyncCreatedV1 value) => new EventData((global::Baseten.AuditLogEventVolumeSyncCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeSyncCreatedV1?(EventData @this) => @this.VolumeSyncCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeSyncCreatedV1? value)
        {
            VolumeSyncCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeSyncCreated(global::Baseten.AuditLogEventVolumeSyncCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventVolumeSyncCanceledV1 value) => new EventData((global::Baseten.AuditLogEventVolumeSyncCanceledV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventVolumeSyncCanceledV1?(EventData @this) => @this.VolumeSyncCanceled;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventVolumeSyncCanceledV1? value)
        {
            VolumeSyncCanceled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromVolumeSyncCanceled(global::Baseten.AuditLogEventVolumeSyncCanceledV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingProjectCreatedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingProjectCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingProjectCreatedV1?(EventData @this) => @this.TrainingProjectCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingProjectCreatedV1? value)
        {
            TrainingProjectCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingProjectCreated(global::Baseten.AuditLogEventTrainingProjectCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingProjectDeletedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingProjectDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingProjectDeletedV1?(EventData @this) => @this.TrainingProjectDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingProjectDeletedV1? value)
        {
            TrainingProjectDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingProjectDeleted(global::Baseten.AuditLogEventTrainingProjectDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobCreatedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobCreatedV1?(EventData @this) => @this.TrainingJobCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobCreatedV1? value)
        {
            TrainingJobCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobCreated(global::Baseten.AuditLogEventTrainingJobCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobStoppedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobStoppedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobStoppedV1?(EventData @this) => @this.TrainingJobStopped;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobStoppedV1? value)
        {
            TrainingJobStopped = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobStopped(global::Baseten.AuditLogEventTrainingJobStoppedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobDeletedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobDeletedV1?(EventData @this) => @this.TrainingJobDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobDeletedV1? value)
        {
            TrainingJobDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobDeleted(global::Baseten.AuditLogEventTrainingJobDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobUpdatedV1?(EventData @this) => @this.TrainingJobUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobUpdatedV1? value)
        {
            TrainingJobUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobUpdated(global::Baseten.AuditLogEventTrainingJobUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1?(EventData @this) => @this.TrainingJobArtifactsDownloaded;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? value)
        {
            TrainingJobArtifactsDownloaded = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobArtifactsDownloaded(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1?(EventData @this) => @this.TrainingJobInteractiveSessionStarted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? value)
        {
            TrainingJobInteractiveSessionStarted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobInteractiveSessionStarted(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1?(EventData @this) => @this.TrainingJobCheckpointTtlUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? value)
        {
            TrainingJobCheckpointTtlUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobCheckpointTtlUpdated(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1?(EventData @this) => @this.LoopsCheckpointTtlUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? value)
        {
            LoopsCheckpointTtlUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsCheckpointTtlUpdated(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1?(EventData @this) => @this.TrainingJobCheckpointDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? value)
        {
            TrainingJobCheckpointDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobCheckpointDeleted(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsCheckpointDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsCheckpointDeletedV1?(EventData @this) => @this.LoopsCheckpointDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? value)
        {
            LoopsCheckpointDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsCheckpointDeleted(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1 value) => new EventData((global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1?(EventData @this) => @this.TrainingJobCheckpointDeployed;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? value)
        {
            TrainingJobCheckpointDeployed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrainingJobCheckpointDeployed(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsCheckpointDeployedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsCheckpointDeployedV1?(EventData @this) => @this.LoopsCheckpointDeployed;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? value)
        {
            LoopsCheckpointDeployed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsCheckpointDeployed(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsRunCreatedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsRunCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsRunCreatedV1?(EventData @this) => @this.LoopsRunCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsRunCreatedV1? value)
        {
            LoopsRunCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsRunCreated(global::Baseten.AuditLogEventLoopsRunCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsRunDeactivatedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsRunDeactivatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsRunDeactivatedV1?(EventData @this) => @this.LoopsRunDeactivated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsRunDeactivatedV1? value)
        {
            LoopsRunDeactivated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsRunDeactivated(global::Baseten.AuditLogEventLoopsRunDeactivatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsSamplerCreatedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsSamplerCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsSamplerCreatedV1?(EventData @this) => @this.LoopsSamplerCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsSamplerCreatedV1? value)
        {
            LoopsSamplerCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsSamplerCreated(global::Baseten.AuditLogEventLoopsSamplerCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1?(EventData @this) => @this.LoopsSamplerDeactivated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? value)
        {
            LoopsSamplerDeactivated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsSamplerDeactivated(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsRunRenamedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsRunRenamedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsRunRenamedV1?(EventData @this) => @this.LoopsRunRenamed;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsRunRenamedV1? value)
        {
            LoopsRunRenamed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsRunRenamed(global::Baseten.AuditLogEventLoopsRunRenamedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventLoopsRunDeletedV1 value) => new EventData((global::Baseten.AuditLogEventLoopsRunDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventLoopsRunDeletedV1?(EventData @this) => @this.LoopsRunDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventLoopsRunDeletedV1? value)
        {
            LoopsRunDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromLoopsRunDeleted(global::Baseten.AuditLogEventLoopsRunDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1?(EventData @this) => @this.TeamTrainingGpuCapacityUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? value)
        {
            TeamTrainingGpuCapacityUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTeamTrainingGpuCapacityUpdated(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1?(EventData @this) => @this.OrganizationCheckpointTtlPolicyUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? value)
        {
            OrganizationCheckpointTtlPolicyUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromOrganizationCheckpointTtlPolicyUpdated(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTelemetryExportCreatedV1 value) => new EventData((global::Baseten.AuditLogEventTelemetryExportCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTelemetryExportCreatedV1?(EventData @this) => @this.TelemetryExportCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTelemetryExportCreatedV1? value)
        {
            TelemetryExportCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTelemetryExportCreated(global::Baseten.AuditLogEventTelemetryExportCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTelemetryExportUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTelemetryExportUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTelemetryExportUpdatedV1?(EventData @this) => @this.TelemetryExportUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTelemetryExportUpdatedV1? value)
        {
            TelemetryExportUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTelemetryExportUpdated(global::Baseten.AuditLogEventTelemetryExportUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTelemetryExportDeletedV1 value) => new EventData((global::Baseten.AuditLogEventTelemetryExportDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTelemetryExportDeletedV1?(EventData @this) => @this.TelemetryExportDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTelemetryExportDeletedV1? value)
        {
            TelemetryExportDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTelemetryExportDeleted(global::Baseten.AuditLogEventTelemetryExportDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventServiceAccountCreatedV1 value) => new EventData((global::Baseten.AuditLogEventServiceAccountCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventServiceAccountCreatedV1?(EventData @this) => @this.ServiceAccountCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventServiceAccountCreatedV1? value)
        {
            ServiceAccountCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromServiceAccountCreated(global::Baseten.AuditLogEventServiceAccountCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventServiceAccountUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventServiceAccountUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventServiceAccountUpdatedV1?(EventData @this) => @this.ServiceAccountUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventServiceAccountUpdatedV1? value)
        {
            ServiceAccountUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromServiceAccountUpdated(global::Baseten.AuditLogEventServiceAccountUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventServiceAccountDeletedV1 value) => new EventData((global::Baseten.AuditLogEventServiceAccountDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventServiceAccountDeletedV1?(EventData @this) => @this.ServiceAccountDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventServiceAccountDeletedV1? value)
        {
            ServiceAccountDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromServiceAccountDeleted(global::Baseten.AuditLogEventServiceAccountDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventIdentityProviderCreatedV1 value) => new EventData((global::Baseten.AuditLogEventIdentityProviderCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventIdentityProviderCreatedV1?(EventData @this) => @this.IdentityProviderCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventIdentityProviderCreatedV1? value)
        {
            IdentityProviderCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromIdentityProviderCreated(global::Baseten.AuditLogEventIdentityProviderCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventIdentityProviderUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventIdentityProviderUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventIdentityProviderUpdatedV1?(EventData @this) => @this.IdentityProviderUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventIdentityProviderUpdatedV1? value)
        {
            IdentityProviderUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromIdentityProviderUpdated(global::Baseten.AuditLogEventIdentityProviderUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventIdentityProviderDeletedV1 value) => new EventData((global::Baseten.AuditLogEventIdentityProviderDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventIdentityProviderDeletedV1?(EventData @this) => @this.IdentityProviderDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventIdentityProviderDeletedV1? value)
        {
            IdentityProviderDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromIdentityProviderDeleted(global::Baseten.AuditLogEventIdentityProviderDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrustRuleCreatedV1 value) => new EventData((global::Baseten.AuditLogEventTrustRuleCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrustRuleCreatedV1?(EventData @this) => @this.TrustRuleCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrustRuleCreatedV1? value)
        {
            TrustRuleCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrustRuleCreated(global::Baseten.AuditLogEventTrustRuleCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrustRuleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventTrustRuleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrustRuleUpdatedV1?(EventData @this) => @this.TrustRuleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrustRuleUpdatedV1? value)
        {
            TrustRuleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrustRuleUpdated(global::Baseten.AuditLogEventTrustRuleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventTrustRuleDeletedV1 value) => new EventData((global::Baseten.AuditLogEventTrustRuleDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventTrustRuleDeletedV1?(EventData @this) => @this.TrustRuleDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventTrustRuleDeletedV1? value)
        {
            TrustRuleDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromTrustRuleDeleted(global::Baseten.AuditLogEventTrustRuleDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventCustomRoleCreatedV1 value) => new EventData((global::Baseten.AuditLogEventCustomRoleCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventCustomRoleCreatedV1?(EventData @this) => @this.CustomRoleCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventCustomRoleCreatedV1? value)
        {
            CustomRoleCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromCustomRoleCreated(global::Baseten.AuditLogEventCustomRoleCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventCustomRoleUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventCustomRoleUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventCustomRoleUpdatedV1?(EventData @this) => @this.CustomRoleUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventCustomRoleUpdatedV1? value)
        {
            CustomRoleUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromCustomRoleUpdated(global::Baseten.AuditLogEventCustomRoleUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventCustomRoleDeletedV1 value) => new EventData((global::Baseten.AuditLogEventCustomRoleDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventCustomRoleDeletedV1?(EventData @this) => @this.CustomRoleDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventCustomRoleDeletedV1? value)
        {
            CustomRoleDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromCustomRoleDeleted(global::Baseten.AuditLogEventCustomRoleDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventRoleAssignmentCreatedV1 value) => new EventData((global::Baseten.AuditLogEventRoleAssignmentCreatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventRoleAssignmentCreatedV1?(EventData @this) => @this.RoleAssignmentCreated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventRoleAssignmentCreatedV1? value)
        {
            RoleAssignmentCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromRoleAssignmentCreated(global::Baseten.AuditLogEventRoleAssignmentCreatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventRoleAssignmentDeletedV1 value) => new EventData((global::Baseten.AuditLogEventRoleAssignmentDeletedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventRoleAssignmentDeletedV1?(EventData @this) => @this.RoleAssignmentDeleted;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventRoleAssignmentDeletedV1? value)
        {
            RoleAssignmentDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromRoleAssignmentDeleted(global::Baseten.AuditLogEventRoleAssignmentDeletedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1?(EventData @this) => @this.OrganizationAccessSettingsUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? value)
        {
            OrganizationAccessSettingsUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromOrganizationAccessSettingsUpdated(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EventData(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1 value) => new EventData((global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1?(EventData @this) => @this.OrganizationDefaultRolesUpdated;

        /// <summary>
        ///
        /// </summary>
        public EventData(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? value)
        {
            OrganizationDefaultRolesUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EventData FromOrganizationDefaultRolesUpdated(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? value) => new EventData(value);

        /// <summary>
        ///
        /// </summary>
        public EventData(
            global::Baseten.AuditLogEntryV1EventDataDiscriminatorEventType? eventType,
            global::Baseten.AuditLogEventModelDeployedV1? modelDeployed,
            global::Baseten.AuditLogEventModelDeploymentActivatedV1? modelDeploymentActivated,
            global::Baseten.AuditLogEventModelDeploymentDeactivatedV1? modelDeploymentDeactivated,
            global::Baseten.AuditLogEventModelDeploymentRetriedV1? modelDeploymentRetried,
            global::Baseten.AuditLogEventModelDeploymentPromotedV1? modelDeploymentPromoted,
            global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1? modelDeploymentAutoscalingSettingsChanged,
            global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1? modelDeploymentRequestBackpressureSettingsChanged,
            global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1? modelDeploymentInstanceTypeChanged,
            global::Baseten.AuditLogEventModelDeploymentDeletedV1? modelDeploymentDeleted,
            global::Baseten.AuditLogEventModelDeletedV1? modelDeleted,
            global::Baseten.AuditLogEventModelRenamedV1? modelRenamed,
            global::Baseten.AuditLogEventChainDeployedV1? chainDeployed,
            global::Baseten.AuditLogEventChainDeploymentActivatedV1? chainDeploymentActivated,
            global::Baseten.AuditLogEventChainDeploymentDeactivatedV1? chainDeploymentDeactivated,
            global::Baseten.AuditLogEventChainDeploymentPromotedV1? chainDeploymentPromoted,
            global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1? chainletAutoscalingSettingsChanged,
            global::Baseten.AuditLogEventChainletInstanceTypeChangedV1? chainletInstanceTypeChanged,
            global::Baseten.AuditLogEventChainDeploymentDeletedV1? chainDeploymentDeleted,
            global::Baseten.AuditLogEventChainDeletedV1? chainDeleted,
            global::Baseten.AuditLogEventChainEnvironmentCreatedV1? chainEnvironmentCreated,
            global::Baseten.AuditLogEventChainEnvironmentUpdatedV1? chainEnvironmentUpdated,
            global::Baseten.AuditLogEventSecretUpdatedV1? secretUpdated,
            global::Baseten.AuditLogEventSecretDeletedV1? secretDeleted,
            global::Baseten.AuditLogEventApiKeyCreatedV1? apiKeyCreated,
            global::Baseten.AuditLogEventApiKeyDeletedV1? apiKeyDeleted,
            global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1? apiKeyLifetimeLimitsUpdated,
            global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1? organizationApiKeySettingsUpdated,
            global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1? organizationIpAllowlistUpdated,
            global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1? teamIpAllowlistUpdated,
            global::Baseten.AuditLogEventGatewayEndpointCreatedV1? gatewayEndpointCreated,
            global::Baseten.AuditLogEventGatewayEndpointUpdatedV1? gatewayEndpointUpdated,
            global::Baseten.AuditLogEventGatewayEndpointDeletedV1? gatewayEndpointDeleted,
            global::Baseten.AuditLogEventProviderConnectionCreatedV1? providerConnectionCreated,
            global::Baseten.AuditLogEventProviderConnectionUpdatedV1? providerConnectionUpdated,
            global::Baseten.AuditLogEventProviderConnectionDeletedV1? providerConnectionDeleted,
            global::Baseten.AuditLogEventGridMachineUserCreatedV1? gridMachineUserCreated,
            global::Baseten.AuditLogEventGridMachineUserUpdatedV1? gridMachineUserUpdated,
            global::Baseten.AuditLogEventGridMachineUserDeletedV1? gridMachineUserDeleted,
            global::Baseten.AuditLogEventGridGuardrailCreatedV1? gridGuardrailCreated,
            global::Baseten.AuditLogEventGridGuardrailUpdatedV1? gridGuardrailUpdated,
            global::Baseten.AuditLogEventGridGuardrailDeletedV1? gridGuardrailDeleted,
            global::Baseten.AuditLogEventUserInvitedV1? userInvited,
            global::Baseten.AuditLogEventUserJoinedOrganizationV1? userJoinedOrganization,
            global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1? webhookSigningSecretCreated,
            global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1? webhookSigningSecretRotated,
            global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1? webhookSigningSecretDeleted,
            global::Baseten.AuditLogEventUserRoleUpdatedV1? userRoleUpdated,
            global::Baseten.AuditLogEventUserTeamRoleUpdatedV1? userTeamRoleUpdated,
            global::Baseten.AuditLogEventUserRemovedFromTeamV1? userRemovedFromTeam,
            global::Baseten.AuditLogEventUserRemovedV1? userRemoved,
            global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1? invitedUserRoleUpdated,
            global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1? invitedUserTeamRoleUpdated,
            global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1? invitedUserRemovedFromTeam,
            global::Baseten.AuditLogEventInvitedUserRemovedV1? invitedUserRemoved,
            global::Baseten.AuditLogEventTeamCreatedV1? teamCreated,
            global::Baseten.AuditLogEventTeamUpdatedV1? teamUpdated,
            global::Baseten.AuditLogEventTeamDeletedV1? teamDeleted,
            global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1? directoryGroupRoleUpdated,
            global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1? requireGroupBasedAdminsEnabled,
            global::Baseten.AuditLogEventEnvironmentCreatedV1? environmentCreated,
            global::Baseten.AuditLogEventEnvironmentUpdatedV1? environmentUpdated,
            global::Baseten.AuditLogEventEnvironmentDeletedV1? environmentDeleted,
            global::Baseten.AuditLogEventReplicaTerminatedV1? replicaTerminated,
            global::Baseten.AuditLogEventModelPromotionControlActionV1? modelPromotionControlAction,
            global::Baseten.AuditLogEventSshCertificateSignedV1? sshCertificateSigned,
            global::Baseten.AuditLogEventVolumeDeletedV1? volumeDeleted,
            global::Baseten.AuditLogEventVolumeVersionDeletedV1? volumeVersionDeleted,
            global::Baseten.AuditLogEventVolumeVersionRestoredV1? volumeVersionRestored,
            global::Baseten.AuditLogEventVolumeTagSetV1? volumeTagSet,
            global::Baseten.AuditLogEventVolumeTagDeletedV1? volumeTagDeleted,
            global::Baseten.AuditLogEventVolumeUpdatedV1? volumeUpdated,
            global::Baseten.AuditLogEventVolumeSyncCreatedV1? volumeSyncCreated,
            global::Baseten.AuditLogEventVolumeSyncCanceledV1? volumeSyncCanceled,
            global::Baseten.AuditLogEventTrainingProjectCreatedV1? trainingProjectCreated,
            global::Baseten.AuditLogEventTrainingProjectDeletedV1? trainingProjectDeleted,
            global::Baseten.AuditLogEventTrainingJobCreatedV1? trainingJobCreated,
            global::Baseten.AuditLogEventTrainingJobStoppedV1? trainingJobStopped,
            global::Baseten.AuditLogEventTrainingJobDeletedV1? trainingJobDeleted,
            global::Baseten.AuditLogEventTrainingJobUpdatedV1? trainingJobUpdated,
            global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1? trainingJobArtifactsDownloaded,
            global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1? trainingJobInteractiveSessionStarted,
            global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1? trainingJobCheckpointTtlUpdated,
            global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1? loopsCheckpointTtlUpdated,
            global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1? trainingJobCheckpointDeleted,
            global::Baseten.AuditLogEventLoopsCheckpointDeletedV1? loopsCheckpointDeleted,
            global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1? trainingJobCheckpointDeployed,
            global::Baseten.AuditLogEventLoopsCheckpointDeployedV1? loopsCheckpointDeployed,
            global::Baseten.AuditLogEventLoopsRunCreatedV1? loopsRunCreated,
            global::Baseten.AuditLogEventLoopsRunDeactivatedV1? loopsRunDeactivated,
            global::Baseten.AuditLogEventLoopsSamplerCreatedV1? loopsSamplerCreated,
            global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1? loopsSamplerDeactivated,
            global::Baseten.AuditLogEventLoopsRunRenamedV1? loopsRunRenamed,
            global::Baseten.AuditLogEventLoopsRunDeletedV1? loopsRunDeleted,
            global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1? teamTrainingGpuCapacityUpdated,
            global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1? organizationCheckpointTtlPolicyUpdated,
            global::Baseten.AuditLogEventTelemetryExportCreatedV1? telemetryExportCreated,
            global::Baseten.AuditLogEventTelemetryExportUpdatedV1? telemetryExportUpdated,
            global::Baseten.AuditLogEventTelemetryExportDeletedV1? telemetryExportDeleted,
            global::Baseten.AuditLogEventServiceAccountCreatedV1? serviceAccountCreated,
            global::Baseten.AuditLogEventServiceAccountUpdatedV1? serviceAccountUpdated,
            global::Baseten.AuditLogEventServiceAccountDeletedV1? serviceAccountDeleted,
            global::Baseten.AuditLogEventIdentityProviderCreatedV1? identityProviderCreated,
            global::Baseten.AuditLogEventIdentityProviderUpdatedV1? identityProviderUpdated,
            global::Baseten.AuditLogEventIdentityProviderDeletedV1? identityProviderDeleted,
            global::Baseten.AuditLogEventTrustRuleCreatedV1? trustRuleCreated,
            global::Baseten.AuditLogEventTrustRuleUpdatedV1? trustRuleUpdated,
            global::Baseten.AuditLogEventTrustRuleDeletedV1? trustRuleDeleted,
            global::Baseten.AuditLogEventCustomRoleCreatedV1? customRoleCreated,
            global::Baseten.AuditLogEventCustomRoleUpdatedV1? customRoleUpdated,
            global::Baseten.AuditLogEventCustomRoleDeletedV1? customRoleDeleted,
            global::Baseten.AuditLogEventRoleAssignmentCreatedV1? roleAssignmentCreated,
            global::Baseten.AuditLogEventRoleAssignmentDeletedV1? roleAssignmentDeleted,
            global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1? organizationAccessSettingsUpdated,
            global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1? organizationDefaultRolesUpdated
            )
        {
            EventType = eventType;

            ModelDeployed = modelDeployed;
            ModelDeploymentActivated = modelDeploymentActivated;
            ModelDeploymentDeactivated = modelDeploymentDeactivated;
            ModelDeploymentRetried = modelDeploymentRetried;
            ModelDeploymentPromoted = modelDeploymentPromoted;
            ModelDeploymentAutoscalingSettingsChanged = modelDeploymentAutoscalingSettingsChanged;
            ModelDeploymentRequestBackpressureSettingsChanged = modelDeploymentRequestBackpressureSettingsChanged;
            ModelDeploymentInstanceTypeChanged = modelDeploymentInstanceTypeChanged;
            ModelDeploymentDeleted = modelDeploymentDeleted;
            ModelDeleted = modelDeleted;
            ModelRenamed = modelRenamed;
            ChainDeployed = chainDeployed;
            ChainDeploymentActivated = chainDeploymentActivated;
            ChainDeploymentDeactivated = chainDeploymentDeactivated;
            ChainDeploymentPromoted = chainDeploymentPromoted;
            ChainletAutoscalingSettingsChanged = chainletAutoscalingSettingsChanged;
            ChainletInstanceTypeChanged = chainletInstanceTypeChanged;
            ChainDeploymentDeleted = chainDeploymentDeleted;
            ChainDeleted = chainDeleted;
            ChainEnvironmentCreated = chainEnvironmentCreated;
            ChainEnvironmentUpdated = chainEnvironmentUpdated;
            SecretUpdated = secretUpdated;
            SecretDeleted = secretDeleted;
            ApiKeyCreated = apiKeyCreated;
            ApiKeyDeleted = apiKeyDeleted;
            ApiKeyLifetimeLimitsUpdated = apiKeyLifetimeLimitsUpdated;
            OrganizationApiKeySettingsUpdated = organizationApiKeySettingsUpdated;
            OrganizationIpAllowlistUpdated = organizationIpAllowlistUpdated;
            TeamIpAllowlistUpdated = teamIpAllowlistUpdated;
            GatewayEndpointCreated = gatewayEndpointCreated;
            GatewayEndpointUpdated = gatewayEndpointUpdated;
            GatewayEndpointDeleted = gatewayEndpointDeleted;
            ProviderConnectionCreated = providerConnectionCreated;
            ProviderConnectionUpdated = providerConnectionUpdated;
            ProviderConnectionDeleted = providerConnectionDeleted;
            GridMachineUserCreated = gridMachineUserCreated;
            GridMachineUserUpdated = gridMachineUserUpdated;
            GridMachineUserDeleted = gridMachineUserDeleted;
            GridGuardrailCreated = gridGuardrailCreated;
            GridGuardrailUpdated = gridGuardrailUpdated;
            GridGuardrailDeleted = gridGuardrailDeleted;
            UserInvited = userInvited;
            UserJoinedOrganization = userJoinedOrganization;
            WebhookSigningSecretCreated = webhookSigningSecretCreated;
            WebhookSigningSecretRotated = webhookSigningSecretRotated;
            WebhookSigningSecretDeleted = webhookSigningSecretDeleted;
            UserRoleUpdated = userRoleUpdated;
            UserTeamRoleUpdated = userTeamRoleUpdated;
            UserRemovedFromTeam = userRemovedFromTeam;
            UserRemoved = userRemoved;
            InvitedUserRoleUpdated = invitedUserRoleUpdated;
            InvitedUserTeamRoleUpdated = invitedUserTeamRoleUpdated;
            InvitedUserRemovedFromTeam = invitedUserRemovedFromTeam;
            InvitedUserRemoved = invitedUserRemoved;
            TeamCreated = teamCreated;
            TeamUpdated = teamUpdated;
            TeamDeleted = teamDeleted;
            DirectoryGroupRoleUpdated = directoryGroupRoleUpdated;
            RequireGroupBasedAdminsEnabled = requireGroupBasedAdminsEnabled;
            EnvironmentCreated = environmentCreated;
            EnvironmentUpdated = environmentUpdated;
            EnvironmentDeleted = environmentDeleted;
            ReplicaTerminated = replicaTerminated;
            ModelPromotionControlAction = modelPromotionControlAction;
            SshCertificateSigned = sshCertificateSigned;
            VolumeDeleted = volumeDeleted;
            VolumeVersionDeleted = volumeVersionDeleted;
            VolumeVersionRestored = volumeVersionRestored;
            VolumeTagSet = volumeTagSet;
            VolumeTagDeleted = volumeTagDeleted;
            VolumeUpdated = volumeUpdated;
            VolumeSyncCreated = volumeSyncCreated;
            VolumeSyncCanceled = volumeSyncCanceled;
            TrainingProjectCreated = trainingProjectCreated;
            TrainingProjectDeleted = trainingProjectDeleted;
            TrainingJobCreated = trainingJobCreated;
            TrainingJobStopped = trainingJobStopped;
            TrainingJobDeleted = trainingJobDeleted;
            TrainingJobUpdated = trainingJobUpdated;
            TrainingJobArtifactsDownloaded = trainingJobArtifactsDownloaded;
            TrainingJobInteractiveSessionStarted = trainingJobInteractiveSessionStarted;
            TrainingJobCheckpointTtlUpdated = trainingJobCheckpointTtlUpdated;
            LoopsCheckpointTtlUpdated = loopsCheckpointTtlUpdated;
            TrainingJobCheckpointDeleted = trainingJobCheckpointDeleted;
            LoopsCheckpointDeleted = loopsCheckpointDeleted;
            TrainingJobCheckpointDeployed = trainingJobCheckpointDeployed;
            LoopsCheckpointDeployed = loopsCheckpointDeployed;
            LoopsRunCreated = loopsRunCreated;
            LoopsRunDeactivated = loopsRunDeactivated;
            LoopsSamplerCreated = loopsSamplerCreated;
            LoopsSamplerDeactivated = loopsSamplerDeactivated;
            LoopsRunRenamed = loopsRunRenamed;
            LoopsRunDeleted = loopsRunDeleted;
            TeamTrainingGpuCapacityUpdated = teamTrainingGpuCapacityUpdated;
            OrganizationCheckpointTtlPolicyUpdated = organizationCheckpointTtlPolicyUpdated;
            TelemetryExportCreated = telemetryExportCreated;
            TelemetryExportUpdated = telemetryExportUpdated;
            TelemetryExportDeleted = telemetryExportDeleted;
            ServiceAccountCreated = serviceAccountCreated;
            ServiceAccountUpdated = serviceAccountUpdated;
            ServiceAccountDeleted = serviceAccountDeleted;
            IdentityProviderCreated = identityProviderCreated;
            IdentityProviderUpdated = identityProviderUpdated;
            IdentityProviderDeleted = identityProviderDeleted;
            TrustRuleCreated = trustRuleCreated;
            TrustRuleUpdated = trustRuleUpdated;
            TrustRuleDeleted = trustRuleDeleted;
            CustomRoleCreated = customRoleCreated;
            CustomRoleUpdated = customRoleUpdated;
            CustomRoleDeleted = customRoleDeleted;
            RoleAssignmentCreated = roleAssignmentCreated;
            RoleAssignmentDeleted = roleAssignmentDeleted;
            OrganizationAccessSettingsUpdated = organizationAccessSettingsUpdated;
            OrganizationDefaultRolesUpdated = organizationDefaultRolesUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OrganizationDefaultRolesUpdated as object ??
            OrganizationAccessSettingsUpdated as object ??
            RoleAssignmentDeleted as object ??
            RoleAssignmentCreated as object ??
            CustomRoleDeleted as object ??
            CustomRoleUpdated as object ??
            CustomRoleCreated as object ??
            TrustRuleDeleted as object ??
            TrustRuleUpdated as object ??
            TrustRuleCreated as object ??
            IdentityProviderDeleted as object ??
            IdentityProviderUpdated as object ??
            IdentityProviderCreated as object ??
            ServiceAccountDeleted as object ??
            ServiceAccountUpdated as object ??
            ServiceAccountCreated as object ??
            TelemetryExportDeleted as object ??
            TelemetryExportUpdated as object ??
            TelemetryExportCreated as object ??
            OrganizationCheckpointTtlPolicyUpdated as object ??
            TeamTrainingGpuCapacityUpdated as object ??
            LoopsRunDeleted as object ??
            LoopsRunRenamed as object ??
            LoopsSamplerDeactivated as object ??
            LoopsSamplerCreated as object ??
            LoopsRunDeactivated as object ??
            LoopsRunCreated as object ??
            LoopsCheckpointDeployed as object ??
            TrainingJobCheckpointDeployed as object ??
            LoopsCheckpointDeleted as object ??
            TrainingJobCheckpointDeleted as object ??
            LoopsCheckpointTtlUpdated as object ??
            TrainingJobCheckpointTtlUpdated as object ??
            TrainingJobInteractiveSessionStarted as object ??
            TrainingJobArtifactsDownloaded as object ??
            TrainingJobUpdated as object ??
            TrainingJobDeleted as object ??
            TrainingJobStopped as object ??
            TrainingJobCreated as object ??
            TrainingProjectDeleted as object ??
            TrainingProjectCreated as object ??
            VolumeSyncCanceled as object ??
            VolumeSyncCreated as object ??
            VolumeUpdated as object ??
            VolumeTagDeleted as object ??
            VolumeTagSet as object ??
            VolumeVersionRestored as object ??
            VolumeVersionDeleted as object ??
            VolumeDeleted as object ??
            SshCertificateSigned as object ??
            ModelPromotionControlAction as object ??
            ReplicaTerminated as object ??
            EnvironmentDeleted as object ??
            EnvironmentUpdated as object ??
            EnvironmentCreated as object ??
            RequireGroupBasedAdminsEnabled as object ??
            DirectoryGroupRoleUpdated as object ??
            TeamDeleted as object ??
            TeamUpdated as object ??
            TeamCreated as object ??
            InvitedUserRemoved as object ??
            InvitedUserRemovedFromTeam as object ??
            InvitedUserTeamRoleUpdated as object ??
            InvitedUserRoleUpdated as object ??
            UserRemoved as object ??
            UserRemovedFromTeam as object ??
            UserTeamRoleUpdated as object ??
            UserRoleUpdated as object ??
            WebhookSigningSecretDeleted as object ??
            WebhookSigningSecretRotated as object ??
            WebhookSigningSecretCreated as object ??
            UserJoinedOrganization as object ??
            UserInvited as object ??
            GridGuardrailDeleted as object ??
            GridGuardrailUpdated as object ??
            GridGuardrailCreated as object ??
            GridMachineUserDeleted as object ??
            GridMachineUserUpdated as object ??
            GridMachineUserCreated as object ??
            ProviderConnectionDeleted as object ??
            ProviderConnectionUpdated as object ??
            ProviderConnectionCreated as object ??
            GatewayEndpointDeleted as object ??
            GatewayEndpointUpdated as object ??
            GatewayEndpointCreated as object ??
            TeamIpAllowlistUpdated as object ??
            OrganizationIpAllowlistUpdated as object ??
            OrganizationApiKeySettingsUpdated as object ??
            ApiKeyLifetimeLimitsUpdated as object ??
            ApiKeyDeleted as object ??
            ApiKeyCreated as object ??
            SecretDeleted as object ??
            SecretUpdated as object ??
            ChainEnvironmentUpdated as object ??
            ChainEnvironmentCreated as object ??
            ChainDeleted as object ??
            ChainDeploymentDeleted as object ??
            ChainletInstanceTypeChanged as object ??
            ChainletAutoscalingSettingsChanged as object ??
            ChainDeploymentPromoted as object ??
            ChainDeploymentDeactivated as object ??
            ChainDeploymentActivated as object ??
            ChainDeployed as object ??
            ModelRenamed as object ??
            ModelDeleted as object ??
            ModelDeploymentDeleted as object ??
            ModelDeploymentInstanceTypeChanged as object ??
            ModelDeploymentRequestBackpressureSettingsChanged as object ??
            ModelDeploymentAutoscalingSettingsChanged as object ??
            ModelDeploymentPromoted as object ??
            ModelDeploymentRetried as object ??
            ModelDeploymentDeactivated as object ??
            ModelDeploymentActivated as object ??
            ModelDeployed as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ModelDeployed?.ToString() ??
            ModelDeploymentActivated?.ToString() ??
            ModelDeploymentDeactivated?.ToString() ??
            ModelDeploymentRetried?.ToString() ??
            ModelDeploymentPromoted?.ToString() ??
            ModelDeploymentAutoscalingSettingsChanged?.ToString() ??
            ModelDeploymentRequestBackpressureSettingsChanged?.ToString() ??
            ModelDeploymentInstanceTypeChanged?.ToString() ??
            ModelDeploymentDeleted?.ToString() ??
            ModelDeleted?.ToString() ??
            ModelRenamed?.ToString() ??
            ChainDeployed?.ToString() ??
            ChainDeploymentActivated?.ToString() ??
            ChainDeploymentDeactivated?.ToString() ??
            ChainDeploymentPromoted?.ToString() ??
            ChainletAutoscalingSettingsChanged?.ToString() ??
            ChainletInstanceTypeChanged?.ToString() ??
            ChainDeploymentDeleted?.ToString() ??
            ChainDeleted?.ToString() ??
            ChainEnvironmentCreated?.ToString() ??
            ChainEnvironmentUpdated?.ToString() ??
            SecretUpdated?.ToString() ??
            SecretDeleted?.ToString() ??
            ApiKeyCreated?.ToString() ??
            ApiKeyDeleted?.ToString() ??
            ApiKeyLifetimeLimitsUpdated?.ToString() ??
            OrganizationApiKeySettingsUpdated?.ToString() ??
            OrganizationIpAllowlistUpdated?.ToString() ??
            TeamIpAllowlistUpdated?.ToString() ??
            GatewayEndpointCreated?.ToString() ??
            GatewayEndpointUpdated?.ToString() ??
            GatewayEndpointDeleted?.ToString() ??
            ProviderConnectionCreated?.ToString() ??
            ProviderConnectionUpdated?.ToString() ??
            ProviderConnectionDeleted?.ToString() ??
            GridMachineUserCreated?.ToString() ??
            GridMachineUserUpdated?.ToString() ??
            GridMachineUserDeleted?.ToString() ??
            GridGuardrailCreated?.ToString() ??
            GridGuardrailUpdated?.ToString() ??
            GridGuardrailDeleted?.ToString() ??
            UserInvited?.ToString() ??
            UserJoinedOrganization?.ToString() ??
            WebhookSigningSecretCreated?.ToString() ??
            WebhookSigningSecretRotated?.ToString() ??
            WebhookSigningSecretDeleted?.ToString() ??
            UserRoleUpdated?.ToString() ??
            UserTeamRoleUpdated?.ToString() ??
            UserRemovedFromTeam?.ToString() ??
            UserRemoved?.ToString() ??
            InvitedUserRoleUpdated?.ToString() ??
            InvitedUserTeamRoleUpdated?.ToString() ??
            InvitedUserRemovedFromTeam?.ToString() ??
            InvitedUserRemoved?.ToString() ??
            TeamCreated?.ToString() ??
            TeamUpdated?.ToString() ??
            TeamDeleted?.ToString() ??
            DirectoryGroupRoleUpdated?.ToString() ??
            RequireGroupBasedAdminsEnabled?.ToString() ??
            EnvironmentCreated?.ToString() ??
            EnvironmentUpdated?.ToString() ??
            EnvironmentDeleted?.ToString() ??
            ReplicaTerminated?.ToString() ??
            ModelPromotionControlAction?.ToString() ??
            SshCertificateSigned?.ToString() ??
            VolumeDeleted?.ToString() ??
            VolumeVersionDeleted?.ToString() ??
            VolumeVersionRestored?.ToString() ??
            VolumeTagSet?.ToString() ??
            VolumeTagDeleted?.ToString() ??
            VolumeUpdated?.ToString() ??
            VolumeSyncCreated?.ToString() ??
            VolumeSyncCanceled?.ToString() ??
            TrainingProjectCreated?.ToString() ??
            TrainingProjectDeleted?.ToString() ??
            TrainingJobCreated?.ToString() ??
            TrainingJobStopped?.ToString() ??
            TrainingJobDeleted?.ToString() ??
            TrainingJobUpdated?.ToString() ??
            TrainingJobArtifactsDownloaded?.ToString() ??
            TrainingJobInteractiveSessionStarted?.ToString() ??
            TrainingJobCheckpointTtlUpdated?.ToString() ??
            LoopsCheckpointTtlUpdated?.ToString() ??
            TrainingJobCheckpointDeleted?.ToString() ??
            LoopsCheckpointDeleted?.ToString() ??
            TrainingJobCheckpointDeployed?.ToString() ??
            LoopsCheckpointDeployed?.ToString() ??
            LoopsRunCreated?.ToString() ??
            LoopsRunDeactivated?.ToString() ??
            LoopsSamplerCreated?.ToString() ??
            LoopsSamplerDeactivated?.ToString() ??
            LoopsRunRenamed?.ToString() ??
            LoopsRunDeleted?.ToString() ??
            TeamTrainingGpuCapacityUpdated?.ToString() ??
            OrganizationCheckpointTtlPolicyUpdated?.ToString() ??
            TelemetryExportCreated?.ToString() ??
            TelemetryExportUpdated?.ToString() ??
            TelemetryExportDeleted?.ToString() ??
            ServiceAccountCreated?.ToString() ??
            ServiceAccountUpdated?.ToString() ??
            ServiceAccountDeleted?.ToString() ??
            IdentityProviderCreated?.ToString() ??
            IdentityProviderUpdated?.ToString() ??
            IdentityProviderDeleted?.ToString() ??
            TrustRuleCreated?.ToString() ??
            TrustRuleUpdated?.ToString() ??
            TrustRuleDeleted?.ToString() ??
            CustomRoleCreated?.ToString() ??
            CustomRoleUpdated?.ToString() ??
            CustomRoleDeleted?.ToString() ??
            RoleAssignmentCreated?.ToString() ??
            RoleAssignmentDeleted?.ToString() ??
            OrganizationAccessSettingsUpdated?.ToString() ??
            OrganizationDefaultRolesUpdated?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && IsOrganizationAccessSettingsUpdated && !IsOrganizationDefaultRolesUpdated || !IsModelDeployed && !IsModelDeploymentActivated && !IsModelDeploymentDeactivated && !IsModelDeploymentRetried && !IsModelDeploymentPromoted && !IsModelDeploymentAutoscalingSettingsChanged && !IsModelDeploymentRequestBackpressureSettingsChanged && !IsModelDeploymentInstanceTypeChanged && !IsModelDeploymentDeleted && !IsModelDeleted && !IsModelRenamed && !IsChainDeployed && !IsChainDeploymentActivated && !IsChainDeploymentDeactivated && !IsChainDeploymentPromoted && !IsChainletAutoscalingSettingsChanged && !IsChainletInstanceTypeChanged && !IsChainDeploymentDeleted && !IsChainDeleted && !IsChainEnvironmentCreated && !IsChainEnvironmentUpdated && !IsSecretUpdated && !IsSecretDeleted && !IsApiKeyCreated && !IsApiKeyDeleted && !IsApiKeyLifetimeLimitsUpdated && !IsOrganizationApiKeySettingsUpdated && !IsOrganizationIpAllowlistUpdated && !IsTeamIpAllowlistUpdated && !IsGatewayEndpointCreated && !IsGatewayEndpointUpdated && !IsGatewayEndpointDeleted && !IsProviderConnectionCreated && !IsProviderConnectionUpdated && !IsProviderConnectionDeleted && !IsGridMachineUserCreated && !IsGridMachineUserUpdated && !IsGridMachineUserDeleted && !IsGridGuardrailCreated && !IsGridGuardrailUpdated && !IsGridGuardrailDeleted && !IsUserInvited && !IsUserJoinedOrganization && !IsWebhookSigningSecretCreated && !IsWebhookSigningSecretRotated && !IsWebhookSigningSecretDeleted && !IsUserRoleUpdated && !IsUserTeamRoleUpdated && !IsUserRemovedFromTeam && !IsUserRemoved && !IsInvitedUserRoleUpdated && !IsInvitedUserTeamRoleUpdated && !IsInvitedUserRemovedFromTeam && !IsInvitedUserRemoved && !IsTeamCreated && !IsTeamUpdated && !IsTeamDeleted && !IsDirectoryGroupRoleUpdated && !IsRequireGroupBasedAdminsEnabled && !IsEnvironmentCreated && !IsEnvironmentUpdated && !IsEnvironmentDeleted && !IsReplicaTerminated && !IsModelPromotionControlAction && !IsSshCertificateSigned && !IsVolumeDeleted && !IsVolumeVersionDeleted && !IsVolumeVersionRestored && !IsVolumeTagSet && !IsVolumeTagDeleted && !IsVolumeUpdated && !IsVolumeSyncCreated && !IsVolumeSyncCanceled && !IsTrainingProjectCreated && !IsTrainingProjectDeleted && !IsTrainingJobCreated && !IsTrainingJobStopped && !IsTrainingJobDeleted && !IsTrainingJobUpdated && !IsTrainingJobArtifactsDownloaded && !IsTrainingJobInteractiveSessionStarted && !IsTrainingJobCheckpointTtlUpdated && !IsLoopsCheckpointTtlUpdated && !IsTrainingJobCheckpointDeleted && !IsLoopsCheckpointDeleted && !IsTrainingJobCheckpointDeployed && !IsLoopsCheckpointDeployed && !IsLoopsRunCreated && !IsLoopsRunDeactivated && !IsLoopsSamplerCreated && !IsLoopsSamplerDeactivated && !IsLoopsRunRenamed && !IsLoopsRunDeleted && !IsTeamTrainingGpuCapacityUpdated && !IsOrganizationCheckpointTtlPolicyUpdated && !IsTelemetryExportCreated && !IsTelemetryExportUpdated && !IsTelemetryExportDeleted && !IsServiceAccountCreated && !IsServiceAccountUpdated && !IsServiceAccountDeleted && !IsIdentityProviderCreated && !IsIdentityProviderUpdated && !IsIdentityProviderDeleted && !IsTrustRuleCreated && !IsTrustRuleUpdated && !IsTrustRuleDeleted && !IsCustomRoleCreated && !IsCustomRoleUpdated && !IsCustomRoleDeleted && !IsRoleAssignmentCreated && !IsRoleAssignmentDeleted && !IsOrganizationAccessSettingsUpdated && IsOrganizationDefaultRolesUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Baseten.AuditLogEventModelDeployedV1, TResult>? modelDeployed = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentActivatedV1, TResult>? modelDeploymentActivated = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentDeactivatedV1, TResult>? modelDeploymentDeactivated = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentRetriedV1, TResult>? modelDeploymentRetried = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentPromotedV1, TResult>? modelDeploymentPromoted = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1, TResult>? modelDeploymentAutoscalingSettingsChanged = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1, TResult>? modelDeploymentRequestBackpressureSettingsChanged = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1, TResult>? modelDeploymentInstanceTypeChanged = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeploymentDeletedV1, TResult>? modelDeploymentDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventModelDeletedV1, TResult>? modelDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventModelRenamedV1, TResult>? modelRenamed = null,
            global::System.Func<global::Baseten.AuditLogEventChainDeployedV1, TResult>? chainDeployed = null,
            global::System.Func<global::Baseten.AuditLogEventChainDeploymentActivatedV1, TResult>? chainDeploymentActivated = null,
            global::System.Func<global::Baseten.AuditLogEventChainDeploymentDeactivatedV1, TResult>? chainDeploymentDeactivated = null,
            global::System.Func<global::Baseten.AuditLogEventChainDeploymentPromotedV1, TResult>? chainDeploymentPromoted = null,
            global::System.Func<global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1, TResult>? chainletAutoscalingSettingsChanged = null,
            global::System.Func<global::Baseten.AuditLogEventChainletInstanceTypeChangedV1, TResult>? chainletInstanceTypeChanged = null,
            global::System.Func<global::Baseten.AuditLogEventChainDeploymentDeletedV1, TResult>? chainDeploymentDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventChainDeletedV1, TResult>? chainDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventChainEnvironmentCreatedV1, TResult>? chainEnvironmentCreated = null,
            global::System.Func<global::Baseten.AuditLogEventChainEnvironmentUpdatedV1, TResult>? chainEnvironmentUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventSecretUpdatedV1, TResult>? secretUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventSecretDeletedV1, TResult>? secretDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventApiKeyCreatedV1, TResult>? apiKeyCreated = null,
            global::System.Func<global::Baseten.AuditLogEventApiKeyDeletedV1, TResult>? apiKeyDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1, TResult>? apiKeyLifetimeLimitsUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1, TResult>? organizationApiKeySettingsUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1, TResult>? organizationIpAllowlistUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1, TResult>? teamIpAllowlistUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventGatewayEndpointCreatedV1, TResult>? gatewayEndpointCreated = null,
            global::System.Func<global::Baseten.AuditLogEventGatewayEndpointUpdatedV1, TResult>? gatewayEndpointUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventGatewayEndpointDeletedV1, TResult>? gatewayEndpointDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventProviderConnectionCreatedV1, TResult>? providerConnectionCreated = null,
            global::System.Func<global::Baseten.AuditLogEventProviderConnectionUpdatedV1, TResult>? providerConnectionUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventProviderConnectionDeletedV1, TResult>? providerConnectionDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventGridMachineUserCreatedV1, TResult>? gridMachineUserCreated = null,
            global::System.Func<global::Baseten.AuditLogEventGridMachineUserUpdatedV1, TResult>? gridMachineUserUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventGridMachineUserDeletedV1, TResult>? gridMachineUserDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventGridGuardrailCreatedV1, TResult>? gridGuardrailCreated = null,
            global::System.Func<global::Baseten.AuditLogEventGridGuardrailUpdatedV1, TResult>? gridGuardrailUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventGridGuardrailDeletedV1, TResult>? gridGuardrailDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventUserInvitedV1, TResult>? userInvited = null,
            global::System.Func<global::Baseten.AuditLogEventUserJoinedOrganizationV1, TResult>? userJoinedOrganization = null,
            global::System.Func<global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1, TResult>? webhookSigningSecretCreated = null,
            global::System.Func<global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1, TResult>? webhookSigningSecretRotated = null,
            global::System.Func<global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1, TResult>? webhookSigningSecretDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventUserRoleUpdatedV1, TResult>? userRoleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventUserTeamRoleUpdatedV1, TResult>? userTeamRoleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventUserRemovedFromTeamV1, TResult>? userRemovedFromTeam = null,
            global::System.Func<global::Baseten.AuditLogEventUserRemovedV1, TResult>? userRemoved = null,
            global::System.Func<global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1, TResult>? invitedUserRoleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1, TResult>? invitedUserTeamRoleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1, TResult>? invitedUserRemovedFromTeam = null,
            global::System.Func<global::Baseten.AuditLogEventInvitedUserRemovedV1, TResult>? invitedUserRemoved = null,
            global::System.Func<global::Baseten.AuditLogEventTeamCreatedV1, TResult>? teamCreated = null,
            global::System.Func<global::Baseten.AuditLogEventTeamUpdatedV1, TResult>? teamUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTeamDeletedV1, TResult>? teamDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1, TResult>? directoryGroupRoleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1, TResult>? requireGroupBasedAdminsEnabled = null,
            global::System.Func<global::Baseten.AuditLogEventEnvironmentCreatedV1, TResult>? environmentCreated = null,
            global::System.Func<global::Baseten.AuditLogEventEnvironmentUpdatedV1, TResult>? environmentUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventEnvironmentDeletedV1, TResult>? environmentDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventReplicaTerminatedV1, TResult>? replicaTerminated = null,
            global::System.Func<global::Baseten.AuditLogEventModelPromotionControlActionV1, TResult>? modelPromotionControlAction = null,
            global::System.Func<global::Baseten.AuditLogEventSshCertificateSignedV1, TResult>? sshCertificateSigned = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeDeletedV1, TResult>? volumeDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeVersionDeletedV1, TResult>? volumeVersionDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeVersionRestoredV1, TResult>? volumeVersionRestored = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeTagSetV1, TResult>? volumeTagSet = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeTagDeletedV1, TResult>? volumeTagDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeUpdatedV1, TResult>? volumeUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeSyncCreatedV1, TResult>? volumeSyncCreated = null,
            global::System.Func<global::Baseten.AuditLogEventVolumeSyncCanceledV1, TResult>? volumeSyncCanceled = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingProjectCreatedV1, TResult>? trainingProjectCreated = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingProjectDeletedV1, TResult>? trainingProjectDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobCreatedV1, TResult>? trainingJobCreated = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobStoppedV1, TResult>? trainingJobStopped = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobDeletedV1, TResult>? trainingJobDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobUpdatedV1, TResult>? trainingJobUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1, TResult>? trainingJobArtifactsDownloaded = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1, TResult>? trainingJobInteractiveSessionStarted = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1, TResult>? trainingJobCheckpointTtlUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1, TResult>? loopsCheckpointTtlUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1, TResult>? trainingJobCheckpointDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsCheckpointDeletedV1, TResult>? loopsCheckpointDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1, TResult>? trainingJobCheckpointDeployed = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsCheckpointDeployedV1, TResult>? loopsCheckpointDeployed = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsRunCreatedV1, TResult>? loopsRunCreated = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsRunDeactivatedV1, TResult>? loopsRunDeactivated = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsSamplerCreatedV1, TResult>? loopsSamplerCreated = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1, TResult>? loopsSamplerDeactivated = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsRunRenamedV1, TResult>? loopsRunRenamed = null,
            global::System.Func<global::Baseten.AuditLogEventLoopsRunDeletedV1, TResult>? loopsRunDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1, TResult>? teamTrainingGpuCapacityUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1, TResult>? organizationCheckpointTtlPolicyUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTelemetryExportCreatedV1, TResult>? telemetryExportCreated = null,
            global::System.Func<global::Baseten.AuditLogEventTelemetryExportUpdatedV1, TResult>? telemetryExportUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTelemetryExportDeletedV1, TResult>? telemetryExportDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventServiceAccountCreatedV1, TResult>? serviceAccountCreated = null,
            global::System.Func<global::Baseten.AuditLogEventServiceAccountUpdatedV1, TResult>? serviceAccountUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventServiceAccountDeletedV1, TResult>? serviceAccountDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventIdentityProviderCreatedV1, TResult>? identityProviderCreated = null,
            global::System.Func<global::Baseten.AuditLogEventIdentityProviderUpdatedV1, TResult>? identityProviderUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventIdentityProviderDeletedV1, TResult>? identityProviderDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventTrustRuleCreatedV1, TResult>? trustRuleCreated = null,
            global::System.Func<global::Baseten.AuditLogEventTrustRuleUpdatedV1, TResult>? trustRuleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventTrustRuleDeletedV1, TResult>? trustRuleDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventCustomRoleCreatedV1, TResult>? customRoleCreated = null,
            global::System.Func<global::Baseten.AuditLogEventCustomRoleUpdatedV1, TResult>? customRoleUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventCustomRoleDeletedV1, TResult>? customRoleDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventRoleAssignmentCreatedV1, TResult>? roleAssignmentCreated = null,
            global::System.Func<global::Baseten.AuditLogEventRoleAssignmentDeletedV1, TResult>? roleAssignmentDeleted = null,
            global::System.Func<global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1, TResult>? organizationAccessSettingsUpdated = null,
            global::System.Func<global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1, TResult>? organizationDefaultRolesUpdated = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ModelDeployed is { } __value0 && modelDeployed != null)
            {
                return modelDeployed(__value0);
            }
            else if (ModelDeploymentActivated is { } __value1 && modelDeploymentActivated != null)
            {
                return modelDeploymentActivated(__value1);
            }
            else if (ModelDeploymentDeactivated is { } __value2 && modelDeploymentDeactivated != null)
            {
                return modelDeploymentDeactivated(__value2);
            }
            else if (ModelDeploymentRetried is { } __value3 && modelDeploymentRetried != null)
            {
                return modelDeploymentRetried(__value3);
            }
            else if (ModelDeploymentPromoted is { } __value4 && modelDeploymentPromoted != null)
            {
                return modelDeploymentPromoted(__value4);
            }
            else if (ModelDeploymentAutoscalingSettingsChanged is { } __value5 && modelDeploymentAutoscalingSettingsChanged != null)
            {
                return modelDeploymentAutoscalingSettingsChanged(__value5);
            }
            else if (ModelDeploymentRequestBackpressureSettingsChanged is { } __value6 && modelDeploymentRequestBackpressureSettingsChanged != null)
            {
                return modelDeploymentRequestBackpressureSettingsChanged(__value6);
            }
            else if (ModelDeploymentInstanceTypeChanged is { } __value7 && modelDeploymentInstanceTypeChanged != null)
            {
                return modelDeploymentInstanceTypeChanged(__value7);
            }
            else if (ModelDeploymentDeleted is { } __value8 && modelDeploymentDeleted != null)
            {
                return modelDeploymentDeleted(__value8);
            }
            else if (ModelDeleted is { } __value9 && modelDeleted != null)
            {
                return modelDeleted(__value9);
            }
            else if (ModelRenamed is { } __value10 && modelRenamed != null)
            {
                return modelRenamed(__value10);
            }
            else if (ChainDeployed is { } __value11 && chainDeployed != null)
            {
                return chainDeployed(__value11);
            }
            else if (ChainDeploymentActivated is { } __value12 && chainDeploymentActivated != null)
            {
                return chainDeploymentActivated(__value12);
            }
            else if (ChainDeploymentDeactivated is { } __value13 && chainDeploymentDeactivated != null)
            {
                return chainDeploymentDeactivated(__value13);
            }
            else if (ChainDeploymentPromoted is { } __value14 && chainDeploymentPromoted != null)
            {
                return chainDeploymentPromoted(__value14);
            }
            else if (ChainletAutoscalingSettingsChanged is { } __value15 && chainletAutoscalingSettingsChanged != null)
            {
                return chainletAutoscalingSettingsChanged(__value15);
            }
            else if (ChainletInstanceTypeChanged is { } __value16 && chainletInstanceTypeChanged != null)
            {
                return chainletInstanceTypeChanged(__value16);
            }
            else if (ChainDeploymentDeleted is { } __value17 && chainDeploymentDeleted != null)
            {
                return chainDeploymentDeleted(__value17);
            }
            else if (ChainDeleted is { } __value18 && chainDeleted != null)
            {
                return chainDeleted(__value18);
            }
            else if (ChainEnvironmentCreated is { } __value19 && chainEnvironmentCreated != null)
            {
                return chainEnvironmentCreated(__value19);
            }
            else if (ChainEnvironmentUpdated is { } __value20 && chainEnvironmentUpdated != null)
            {
                return chainEnvironmentUpdated(__value20);
            }
            else if (SecretUpdated is { } __value21 && secretUpdated != null)
            {
                return secretUpdated(__value21);
            }
            else if (SecretDeleted is { } __value22 && secretDeleted != null)
            {
                return secretDeleted(__value22);
            }
            else if (ApiKeyCreated is { } __value23 && apiKeyCreated != null)
            {
                return apiKeyCreated(__value23);
            }
            else if (ApiKeyDeleted is { } __value24 && apiKeyDeleted != null)
            {
                return apiKeyDeleted(__value24);
            }
            else if (ApiKeyLifetimeLimitsUpdated is { } __value25 && apiKeyLifetimeLimitsUpdated != null)
            {
                return apiKeyLifetimeLimitsUpdated(__value25);
            }
            else if (OrganizationApiKeySettingsUpdated is { } __value26 && organizationApiKeySettingsUpdated != null)
            {
                return organizationApiKeySettingsUpdated(__value26);
            }
            else if (OrganizationIpAllowlistUpdated is { } __value27 && organizationIpAllowlistUpdated != null)
            {
                return organizationIpAllowlistUpdated(__value27);
            }
            else if (TeamIpAllowlistUpdated is { } __value28 && teamIpAllowlistUpdated != null)
            {
                return teamIpAllowlistUpdated(__value28);
            }
            else if (GatewayEndpointCreated is { } __value29 && gatewayEndpointCreated != null)
            {
                return gatewayEndpointCreated(__value29);
            }
            else if (GatewayEndpointUpdated is { } __value30 && gatewayEndpointUpdated != null)
            {
                return gatewayEndpointUpdated(__value30);
            }
            else if (GatewayEndpointDeleted is { } __value31 && gatewayEndpointDeleted != null)
            {
                return gatewayEndpointDeleted(__value31);
            }
            else if (ProviderConnectionCreated is { } __value32 && providerConnectionCreated != null)
            {
                return providerConnectionCreated(__value32);
            }
            else if (ProviderConnectionUpdated is { } __value33 && providerConnectionUpdated != null)
            {
                return providerConnectionUpdated(__value33);
            }
            else if (ProviderConnectionDeleted is { } __value34 && providerConnectionDeleted != null)
            {
                return providerConnectionDeleted(__value34);
            }
            else if (GridMachineUserCreated is { } __value35 && gridMachineUserCreated != null)
            {
                return gridMachineUserCreated(__value35);
            }
            else if (GridMachineUserUpdated is { } __value36 && gridMachineUserUpdated != null)
            {
                return gridMachineUserUpdated(__value36);
            }
            else if (GridMachineUserDeleted is { } __value37 && gridMachineUserDeleted != null)
            {
                return gridMachineUserDeleted(__value37);
            }
            else if (GridGuardrailCreated is { } __value38 && gridGuardrailCreated != null)
            {
                return gridGuardrailCreated(__value38);
            }
            else if (GridGuardrailUpdated is { } __value39 && gridGuardrailUpdated != null)
            {
                return gridGuardrailUpdated(__value39);
            }
            else if (GridGuardrailDeleted is { } __value40 && gridGuardrailDeleted != null)
            {
                return gridGuardrailDeleted(__value40);
            }
            else if (UserInvited is { } __value41 && userInvited != null)
            {
                return userInvited(__value41);
            }
            else if (UserJoinedOrganization is { } __value42 && userJoinedOrganization != null)
            {
                return userJoinedOrganization(__value42);
            }
            else if (WebhookSigningSecretCreated is { } __value43 && webhookSigningSecretCreated != null)
            {
                return webhookSigningSecretCreated(__value43);
            }
            else if (WebhookSigningSecretRotated is { } __value44 && webhookSigningSecretRotated != null)
            {
                return webhookSigningSecretRotated(__value44);
            }
            else if (WebhookSigningSecretDeleted is { } __value45 && webhookSigningSecretDeleted != null)
            {
                return webhookSigningSecretDeleted(__value45);
            }
            else if (UserRoleUpdated is { } __value46 && userRoleUpdated != null)
            {
                return userRoleUpdated(__value46);
            }
            else if (UserTeamRoleUpdated is { } __value47 && userTeamRoleUpdated != null)
            {
                return userTeamRoleUpdated(__value47);
            }
            else if (UserRemovedFromTeam is { } __value48 && userRemovedFromTeam != null)
            {
                return userRemovedFromTeam(__value48);
            }
            else if (UserRemoved is { } __value49 && userRemoved != null)
            {
                return userRemoved(__value49);
            }
            else if (InvitedUserRoleUpdated is { } __value50 && invitedUserRoleUpdated != null)
            {
                return invitedUserRoleUpdated(__value50);
            }
            else if (InvitedUserTeamRoleUpdated is { } __value51 && invitedUserTeamRoleUpdated != null)
            {
                return invitedUserTeamRoleUpdated(__value51);
            }
            else if (InvitedUserRemovedFromTeam is { } __value52 && invitedUserRemovedFromTeam != null)
            {
                return invitedUserRemovedFromTeam(__value52);
            }
            else if (InvitedUserRemoved is { } __value53 && invitedUserRemoved != null)
            {
                return invitedUserRemoved(__value53);
            }
            else if (TeamCreated is { } __value54 && teamCreated != null)
            {
                return teamCreated(__value54);
            }
            else if (TeamUpdated is { } __value55 && teamUpdated != null)
            {
                return teamUpdated(__value55);
            }
            else if (TeamDeleted is { } __value56 && teamDeleted != null)
            {
                return teamDeleted(__value56);
            }
            else if (DirectoryGroupRoleUpdated is { } __value57 && directoryGroupRoleUpdated != null)
            {
                return directoryGroupRoleUpdated(__value57);
            }
            else if (RequireGroupBasedAdminsEnabled is { } __value58 && requireGroupBasedAdminsEnabled != null)
            {
                return requireGroupBasedAdminsEnabled(__value58);
            }
            else if (EnvironmentCreated is { } __value59 && environmentCreated != null)
            {
                return environmentCreated(__value59);
            }
            else if (EnvironmentUpdated is { } __value60 && environmentUpdated != null)
            {
                return environmentUpdated(__value60);
            }
            else if (EnvironmentDeleted is { } __value61 && environmentDeleted != null)
            {
                return environmentDeleted(__value61);
            }
            else if (ReplicaTerminated is { } __value62 && replicaTerminated != null)
            {
                return replicaTerminated(__value62);
            }
            else if (ModelPromotionControlAction is { } __value63 && modelPromotionControlAction != null)
            {
                return modelPromotionControlAction(__value63);
            }
            else if (SshCertificateSigned is { } __value64 && sshCertificateSigned != null)
            {
                return sshCertificateSigned(__value64);
            }
            else if (VolumeDeleted is { } __value65 && volumeDeleted != null)
            {
                return volumeDeleted(__value65);
            }
            else if (VolumeVersionDeleted is { } __value66 && volumeVersionDeleted != null)
            {
                return volumeVersionDeleted(__value66);
            }
            else if (VolumeVersionRestored is { } __value67 && volumeVersionRestored != null)
            {
                return volumeVersionRestored(__value67);
            }
            else if (VolumeTagSet is { } __value68 && volumeTagSet != null)
            {
                return volumeTagSet(__value68);
            }
            else if (VolumeTagDeleted is { } __value69 && volumeTagDeleted != null)
            {
                return volumeTagDeleted(__value69);
            }
            else if (VolumeUpdated is { } __value70 && volumeUpdated != null)
            {
                return volumeUpdated(__value70);
            }
            else if (VolumeSyncCreated is { } __value71 && volumeSyncCreated != null)
            {
                return volumeSyncCreated(__value71);
            }
            else if (VolumeSyncCanceled is { } __value72 && volumeSyncCanceled != null)
            {
                return volumeSyncCanceled(__value72);
            }
            else if (TrainingProjectCreated is { } __value73 && trainingProjectCreated != null)
            {
                return trainingProjectCreated(__value73);
            }
            else if (TrainingProjectDeleted is { } __value74 && trainingProjectDeleted != null)
            {
                return trainingProjectDeleted(__value74);
            }
            else if (TrainingJobCreated is { } __value75 && trainingJobCreated != null)
            {
                return trainingJobCreated(__value75);
            }
            else if (TrainingJobStopped is { } __value76 && trainingJobStopped != null)
            {
                return trainingJobStopped(__value76);
            }
            else if (TrainingJobDeleted is { } __value77 && trainingJobDeleted != null)
            {
                return trainingJobDeleted(__value77);
            }
            else if (TrainingJobUpdated is { } __value78 && trainingJobUpdated != null)
            {
                return trainingJobUpdated(__value78);
            }
            else if (TrainingJobArtifactsDownloaded is { } __value79 && trainingJobArtifactsDownloaded != null)
            {
                return trainingJobArtifactsDownloaded(__value79);
            }
            else if (TrainingJobInteractiveSessionStarted is { } __value80 && trainingJobInteractiveSessionStarted != null)
            {
                return trainingJobInteractiveSessionStarted(__value80);
            }
            else if (TrainingJobCheckpointTtlUpdated is { } __value81 && trainingJobCheckpointTtlUpdated != null)
            {
                return trainingJobCheckpointTtlUpdated(__value81);
            }
            else if (LoopsCheckpointTtlUpdated is { } __value82 && loopsCheckpointTtlUpdated != null)
            {
                return loopsCheckpointTtlUpdated(__value82);
            }
            else if (TrainingJobCheckpointDeleted is { } __value83 && trainingJobCheckpointDeleted != null)
            {
                return trainingJobCheckpointDeleted(__value83);
            }
            else if (LoopsCheckpointDeleted is { } __value84 && loopsCheckpointDeleted != null)
            {
                return loopsCheckpointDeleted(__value84);
            }
            else if (TrainingJobCheckpointDeployed is { } __value85 && trainingJobCheckpointDeployed != null)
            {
                return trainingJobCheckpointDeployed(__value85);
            }
            else if (LoopsCheckpointDeployed is { } __value86 && loopsCheckpointDeployed != null)
            {
                return loopsCheckpointDeployed(__value86);
            }
            else if (LoopsRunCreated is { } __value87 && loopsRunCreated != null)
            {
                return loopsRunCreated(__value87);
            }
            else if (LoopsRunDeactivated is { } __value88 && loopsRunDeactivated != null)
            {
                return loopsRunDeactivated(__value88);
            }
            else if (LoopsSamplerCreated is { } __value89 && loopsSamplerCreated != null)
            {
                return loopsSamplerCreated(__value89);
            }
            else if (LoopsSamplerDeactivated is { } __value90 && loopsSamplerDeactivated != null)
            {
                return loopsSamplerDeactivated(__value90);
            }
            else if (LoopsRunRenamed is { } __value91 && loopsRunRenamed != null)
            {
                return loopsRunRenamed(__value91);
            }
            else if (LoopsRunDeleted is { } __value92 && loopsRunDeleted != null)
            {
                return loopsRunDeleted(__value92);
            }
            else if (TeamTrainingGpuCapacityUpdated is { } __value93 && teamTrainingGpuCapacityUpdated != null)
            {
                return teamTrainingGpuCapacityUpdated(__value93);
            }
            else if (OrganizationCheckpointTtlPolicyUpdated is { } __value94 && organizationCheckpointTtlPolicyUpdated != null)
            {
                return organizationCheckpointTtlPolicyUpdated(__value94);
            }
            else if (TelemetryExportCreated is { } __value95 && telemetryExportCreated != null)
            {
                return telemetryExportCreated(__value95);
            }
            else if (TelemetryExportUpdated is { } __value96 && telemetryExportUpdated != null)
            {
                return telemetryExportUpdated(__value96);
            }
            else if (TelemetryExportDeleted is { } __value97 && telemetryExportDeleted != null)
            {
                return telemetryExportDeleted(__value97);
            }
            else if (ServiceAccountCreated is { } __value98 && serviceAccountCreated != null)
            {
                return serviceAccountCreated(__value98);
            }
            else if (ServiceAccountUpdated is { } __value99 && serviceAccountUpdated != null)
            {
                return serviceAccountUpdated(__value99);
            }
            else if (ServiceAccountDeleted is { } __value100 && serviceAccountDeleted != null)
            {
                return serviceAccountDeleted(__value100);
            }
            else if (IdentityProviderCreated is { } __value101 && identityProviderCreated != null)
            {
                return identityProviderCreated(__value101);
            }
            else if (IdentityProviderUpdated is { } __value102 && identityProviderUpdated != null)
            {
                return identityProviderUpdated(__value102);
            }
            else if (IdentityProviderDeleted is { } __value103 && identityProviderDeleted != null)
            {
                return identityProviderDeleted(__value103);
            }
            else if (TrustRuleCreated is { } __value104 && trustRuleCreated != null)
            {
                return trustRuleCreated(__value104);
            }
            else if (TrustRuleUpdated is { } __value105 && trustRuleUpdated != null)
            {
                return trustRuleUpdated(__value105);
            }
            else if (TrustRuleDeleted is { } __value106 && trustRuleDeleted != null)
            {
                return trustRuleDeleted(__value106);
            }
            else if (CustomRoleCreated is { } __value107 && customRoleCreated != null)
            {
                return customRoleCreated(__value107);
            }
            else if (CustomRoleUpdated is { } __value108 && customRoleUpdated != null)
            {
                return customRoleUpdated(__value108);
            }
            else if (CustomRoleDeleted is { } __value109 && customRoleDeleted != null)
            {
                return customRoleDeleted(__value109);
            }
            else if (RoleAssignmentCreated is { } __value110 && roleAssignmentCreated != null)
            {
                return roleAssignmentCreated(__value110);
            }
            else if (RoleAssignmentDeleted is { } __value111 && roleAssignmentDeleted != null)
            {
                return roleAssignmentDeleted(__value111);
            }
            else if (OrganizationAccessSettingsUpdated is { } __value112 && organizationAccessSettingsUpdated != null)
            {
                return organizationAccessSettingsUpdated(__value112);
            }
            else if (OrganizationDefaultRolesUpdated is { } __value113 && organizationDefaultRolesUpdated != null)
            {
                return organizationDefaultRolesUpdated(__value113);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Baseten.AuditLogEventModelDeployedV1>? modelDeployed = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentActivatedV1>? modelDeploymentActivated = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentDeactivatedV1>? modelDeploymentDeactivated = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentRetriedV1>? modelDeploymentRetried = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentPromotedV1>? modelDeploymentPromoted = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1>? modelDeploymentAutoscalingSettingsChanged = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1>? modelDeploymentRequestBackpressureSettingsChanged = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1>? modelDeploymentInstanceTypeChanged = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeploymentDeletedV1>? modelDeploymentDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventModelDeletedV1>? modelDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventModelRenamedV1>? modelRenamed = null,

            global::System.Action<global::Baseten.AuditLogEventChainDeployedV1>? chainDeployed = null,

            global::System.Action<global::Baseten.AuditLogEventChainDeploymentActivatedV1>? chainDeploymentActivated = null,

            global::System.Action<global::Baseten.AuditLogEventChainDeploymentDeactivatedV1>? chainDeploymentDeactivated = null,

            global::System.Action<global::Baseten.AuditLogEventChainDeploymentPromotedV1>? chainDeploymentPromoted = null,

            global::System.Action<global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1>? chainletAutoscalingSettingsChanged = null,

            global::System.Action<global::Baseten.AuditLogEventChainletInstanceTypeChangedV1>? chainletInstanceTypeChanged = null,

            global::System.Action<global::Baseten.AuditLogEventChainDeploymentDeletedV1>? chainDeploymentDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventChainDeletedV1>? chainDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventChainEnvironmentCreatedV1>? chainEnvironmentCreated = null,

            global::System.Action<global::Baseten.AuditLogEventChainEnvironmentUpdatedV1>? chainEnvironmentUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventSecretUpdatedV1>? secretUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventSecretDeletedV1>? secretDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventApiKeyCreatedV1>? apiKeyCreated = null,

            global::System.Action<global::Baseten.AuditLogEventApiKeyDeletedV1>? apiKeyDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1>? apiKeyLifetimeLimitsUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1>? organizationApiKeySettingsUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1>? organizationIpAllowlistUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1>? teamIpAllowlistUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventGatewayEndpointCreatedV1>? gatewayEndpointCreated = null,

            global::System.Action<global::Baseten.AuditLogEventGatewayEndpointUpdatedV1>? gatewayEndpointUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventGatewayEndpointDeletedV1>? gatewayEndpointDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventProviderConnectionCreatedV1>? providerConnectionCreated = null,

            global::System.Action<global::Baseten.AuditLogEventProviderConnectionUpdatedV1>? providerConnectionUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventProviderConnectionDeletedV1>? providerConnectionDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventGridMachineUserCreatedV1>? gridMachineUserCreated = null,

            global::System.Action<global::Baseten.AuditLogEventGridMachineUserUpdatedV1>? gridMachineUserUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventGridMachineUserDeletedV1>? gridMachineUserDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventGridGuardrailCreatedV1>? gridGuardrailCreated = null,

            global::System.Action<global::Baseten.AuditLogEventGridGuardrailUpdatedV1>? gridGuardrailUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventGridGuardrailDeletedV1>? gridGuardrailDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventUserInvitedV1>? userInvited = null,

            global::System.Action<global::Baseten.AuditLogEventUserJoinedOrganizationV1>? userJoinedOrganization = null,

            global::System.Action<global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1>? webhookSigningSecretCreated = null,

            global::System.Action<global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1>? webhookSigningSecretRotated = null,

            global::System.Action<global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1>? webhookSigningSecretDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventUserRoleUpdatedV1>? userRoleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventUserTeamRoleUpdatedV1>? userTeamRoleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventUserRemovedFromTeamV1>? userRemovedFromTeam = null,

            global::System.Action<global::Baseten.AuditLogEventUserRemovedV1>? userRemoved = null,

            global::System.Action<global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1>? invitedUserRoleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1>? invitedUserTeamRoleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1>? invitedUserRemovedFromTeam = null,

            global::System.Action<global::Baseten.AuditLogEventInvitedUserRemovedV1>? invitedUserRemoved = null,

            global::System.Action<global::Baseten.AuditLogEventTeamCreatedV1>? teamCreated = null,

            global::System.Action<global::Baseten.AuditLogEventTeamUpdatedV1>? teamUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTeamDeletedV1>? teamDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1>? directoryGroupRoleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1>? requireGroupBasedAdminsEnabled = null,

            global::System.Action<global::Baseten.AuditLogEventEnvironmentCreatedV1>? environmentCreated = null,

            global::System.Action<global::Baseten.AuditLogEventEnvironmentUpdatedV1>? environmentUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventEnvironmentDeletedV1>? environmentDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventReplicaTerminatedV1>? replicaTerminated = null,

            global::System.Action<global::Baseten.AuditLogEventModelPromotionControlActionV1>? modelPromotionControlAction = null,

            global::System.Action<global::Baseten.AuditLogEventSshCertificateSignedV1>? sshCertificateSigned = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeDeletedV1>? volumeDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeVersionDeletedV1>? volumeVersionDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeVersionRestoredV1>? volumeVersionRestored = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeTagSetV1>? volumeTagSet = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeTagDeletedV1>? volumeTagDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeUpdatedV1>? volumeUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeSyncCreatedV1>? volumeSyncCreated = null,

            global::System.Action<global::Baseten.AuditLogEventVolumeSyncCanceledV1>? volumeSyncCanceled = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingProjectCreatedV1>? trainingProjectCreated = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingProjectDeletedV1>? trainingProjectDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobCreatedV1>? trainingJobCreated = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobStoppedV1>? trainingJobStopped = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobDeletedV1>? trainingJobDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobUpdatedV1>? trainingJobUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1>? trainingJobArtifactsDownloaded = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1>? trainingJobInteractiveSessionStarted = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1>? trainingJobCheckpointTtlUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1>? loopsCheckpointTtlUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1>? trainingJobCheckpointDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsCheckpointDeletedV1>? loopsCheckpointDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1>? trainingJobCheckpointDeployed = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsCheckpointDeployedV1>? loopsCheckpointDeployed = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsRunCreatedV1>? loopsRunCreated = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsRunDeactivatedV1>? loopsRunDeactivated = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsSamplerCreatedV1>? loopsSamplerCreated = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1>? loopsSamplerDeactivated = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsRunRenamedV1>? loopsRunRenamed = null,

            global::System.Action<global::Baseten.AuditLogEventLoopsRunDeletedV1>? loopsRunDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1>? teamTrainingGpuCapacityUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1>? organizationCheckpointTtlPolicyUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTelemetryExportCreatedV1>? telemetryExportCreated = null,

            global::System.Action<global::Baseten.AuditLogEventTelemetryExportUpdatedV1>? telemetryExportUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTelemetryExportDeletedV1>? telemetryExportDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventServiceAccountCreatedV1>? serviceAccountCreated = null,

            global::System.Action<global::Baseten.AuditLogEventServiceAccountUpdatedV1>? serviceAccountUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventServiceAccountDeletedV1>? serviceAccountDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventIdentityProviderCreatedV1>? identityProviderCreated = null,

            global::System.Action<global::Baseten.AuditLogEventIdentityProviderUpdatedV1>? identityProviderUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventIdentityProviderDeletedV1>? identityProviderDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventTrustRuleCreatedV1>? trustRuleCreated = null,

            global::System.Action<global::Baseten.AuditLogEventTrustRuleUpdatedV1>? trustRuleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventTrustRuleDeletedV1>? trustRuleDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventCustomRoleCreatedV1>? customRoleCreated = null,

            global::System.Action<global::Baseten.AuditLogEventCustomRoleUpdatedV1>? customRoleUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventCustomRoleDeletedV1>? customRoleDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventRoleAssignmentCreatedV1>? roleAssignmentCreated = null,

            global::System.Action<global::Baseten.AuditLogEventRoleAssignmentDeletedV1>? roleAssignmentDeleted = null,

            global::System.Action<global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1>? organizationAccessSettingsUpdated = null,

            global::System.Action<global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1>? organizationDefaultRolesUpdated = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ModelDeployed is { } __value0)
            {
                modelDeployed?.Invoke(__value0);
            }
            else if (ModelDeploymentActivated is { } __value1)
            {
                modelDeploymentActivated?.Invoke(__value1);
            }
            else if (ModelDeploymentDeactivated is { } __value2)
            {
                modelDeploymentDeactivated?.Invoke(__value2);
            }
            else if (ModelDeploymentRetried is { } __value3)
            {
                modelDeploymentRetried?.Invoke(__value3);
            }
            else if (ModelDeploymentPromoted is { } __value4)
            {
                modelDeploymentPromoted?.Invoke(__value4);
            }
            else if (ModelDeploymentAutoscalingSettingsChanged is { } __value5)
            {
                modelDeploymentAutoscalingSettingsChanged?.Invoke(__value5);
            }
            else if (ModelDeploymentRequestBackpressureSettingsChanged is { } __value6)
            {
                modelDeploymentRequestBackpressureSettingsChanged?.Invoke(__value6);
            }
            else if (ModelDeploymentInstanceTypeChanged is { } __value7)
            {
                modelDeploymentInstanceTypeChanged?.Invoke(__value7);
            }
            else if (ModelDeploymentDeleted is { } __value8)
            {
                modelDeploymentDeleted?.Invoke(__value8);
            }
            else if (ModelDeleted is { } __value9)
            {
                modelDeleted?.Invoke(__value9);
            }
            else if (ModelRenamed is { } __value10)
            {
                modelRenamed?.Invoke(__value10);
            }
            else if (ChainDeployed is { } __value11)
            {
                chainDeployed?.Invoke(__value11);
            }
            else if (ChainDeploymentActivated is { } __value12)
            {
                chainDeploymentActivated?.Invoke(__value12);
            }
            else if (ChainDeploymentDeactivated is { } __value13)
            {
                chainDeploymentDeactivated?.Invoke(__value13);
            }
            else if (ChainDeploymentPromoted is { } __value14)
            {
                chainDeploymentPromoted?.Invoke(__value14);
            }
            else if (ChainletAutoscalingSettingsChanged is { } __value15)
            {
                chainletAutoscalingSettingsChanged?.Invoke(__value15);
            }
            else if (ChainletInstanceTypeChanged is { } __value16)
            {
                chainletInstanceTypeChanged?.Invoke(__value16);
            }
            else if (ChainDeploymentDeleted is { } __value17)
            {
                chainDeploymentDeleted?.Invoke(__value17);
            }
            else if (ChainDeleted is { } __value18)
            {
                chainDeleted?.Invoke(__value18);
            }
            else if (ChainEnvironmentCreated is { } __value19)
            {
                chainEnvironmentCreated?.Invoke(__value19);
            }
            else if (ChainEnvironmentUpdated is { } __value20)
            {
                chainEnvironmentUpdated?.Invoke(__value20);
            }
            else if (SecretUpdated is { } __value21)
            {
                secretUpdated?.Invoke(__value21);
            }
            else if (SecretDeleted is { } __value22)
            {
                secretDeleted?.Invoke(__value22);
            }
            else if (ApiKeyCreated is { } __value23)
            {
                apiKeyCreated?.Invoke(__value23);
            }
            else if (ApiKeyDeleted is { } __value24)
            {
                apiKeyDeleted?.Invoke(__value24);
            }
            else if (ApiKeyLifetimeLimitsUpdated is { } __value25)
            {
                apiKeyLifetimeLimitsUpdated?.Invoke(__value25);
            }
            else if (OrganizationApiKeySettingsUpdated is { } __value26)
            {
                organizationApiKeySettingsUpdated?.Invoke(__value26);
            }
            else if (OrganizationIpAllowlistUpdated is { } __value27)
            {
                organizationIpAllowlistUpdated?.Invoke(__value27);
            }
            else if (TeamIpAllowlistUpdated is { } __value28)
            {
                teamIpAllowlistUpdated?.Invoke(__value28);
            }
            else if (GatewayEndpointCreated is { } __value29)
            {
                gatewayEndpointCreated?.Invoke(__value29);
            }
            else if (GatewayEndpointUpdated is { } __value30)
            {
                gatewayEndpointUpdated?.Invoke(__value30);
            }
            else if (GatewayEndpointDeleted is { } __value31)
            {
                gatewayEndpointDeleted?.Invoke(__value31);
            }
            else if (ProviderConnectionCreated is { } __value32)
            {
                providerConnectionCreated?.Invoke(__value32);
            }
            else if (ProviderConnectionUpdated is { } __value33)
            {
                providerConnectionUpdated?.Invoke(__value33);
            }
            else if (ProviderConnectionDeleted is { } __value34)
            {
                providerConnectionDeleted?.Invoke(__value34);
            }
            else if (GridMachineUserCreated is { } __value35)
            {
                gridMachineUserCreated?.Invoke(__value35);
            }
            else if (GridMachineUserUpdated is { } __value36)
            {
                gridMachineUserUpdated?.Invoke(__value36);
            }
            else if (GridMachineUserDeleted is { } __value37)
            {
                gridMachineUserDeleted?.Invoke(__value37);
            }
            else if (GridGuardrailCreated is { } __value38)
            {
                gridGuardrailCreated?.Invoke(__value38);
            }
            else if (GridGuardrailUpdated is { } __value39)
            {
                gridGuardrailUpdated?.Invoke(__value39);
            }
            else if (GridGuardrailDeleted is { } __value40)
            {
                gridGuardrailDeleted?.Invoke(__value40);
            }
            else if (UserInvited is { } __value41)
            {
                userInvited?.Invoke(__value41);
            }
            else if (UserJoinedOrganization is { } __value42)
            {
                userJoinedOrganization?.Invoke(__value42);
            }
            else if (WebhookSigningSecretCreated is { } __value43)
            {
                webhookSigningSecretCreated?.Invoke(__value43);
            }
            else if (WebhookSigningSecretRotated is { } __value44)
            {
                webhookSigningSecretRotated?.Invoke(__value44);
            }
            else if (WebhookSigningSecretDeleted is { } __value45)
            {
                webhookSigningSecretDeleted?.Invoke(__value45);
            }
            else if (UserRoleUpdated is { } __value46)
            {
                userRoleUpdated?.Invoke(__value46);
            }
            else if (UserTeamRoleUpdated is { } __value47)
            {
                userTeamRoleUpdated?.Invoke(__value47);
            }
            else if (UserRemovedFromTeam is { } __value48)
            {
                userRemovedFromTeam?.Invoke(__value48);
            }
            else if (UserRemoved is { } __value49)
            {
                userRemoved?.Invoke(__value49);
            }
            else if (InvitedUserRoleUpdated is { } __value50)
            {
                invitedUserRoleUpdated?.Invoke(__value50);
            }
            else if (InvitedUserTeamRoleUpdated is { } __value51)
            {
                invitedUserTeamRoleUpdated?.Invoke(__value51);
            }
            else if (InvitedUserRemovedFromTeam is { } __value52)
            {
                invitedUserRemovedFromTeam?.Invoke(__value52);
            }
            else if (InvitedUserRemoved is { } __value53)
            {
                invitedUserRemoved?.Invoke(__value53);
            }
            else if (TeamCreated is { } __value54)
            {
                teamCreated?.Invoke(__value54);
            }
            else if (TeamUpdated is { } __value55)
            {
                teamUpdated?.Invoke(__value55);
            }
            else if (TeamDeleted is { } __value56)
            {
                teamDeleted?.Invoke(__value56);
            }
            else if (DirectoryGroupRoleUpdated is { } __value57)
            {
                directoryGroupRoleUpdated?.Invoke(__value57);
            }
            else if (RequireGroupBasedAdminsEnabled is { } __value58)
            {
                requireGroupBasedAdminsEnabled?.Invoke(__value58);
            }
            else if (EnvironmentCreated is { } __value59)
            {
                environmentCreated?.Invoke(__value59);
            }
            else if (EnvironmentUpdated is { } __value60)
            {
                environmentUpdated?.Invoke(__value60);
            }
            else if (EnvironmentDeleted is { } __value61)
            {
                environmentDeleted?.Invoke(__value61);
            }
            else if (ReplicaTerminated is { } __value62)
            {
                replicaTerminated?.Invoke(__value62);
            }
            else if (ModelPromotionControlAction is { } __value63)
            {
                modelPromotionControlAction?.Invoke(__value63);
            }
            else if (SshCertificateSigned is { } __value64)
            {
                sshCertificateSigned?.Invoke(__value64);
            }
            else if (VolumeDeleted is { } __value65)
            {
                volumeDeleted?.Invoke(__value65);
            }
            else if (VolumeVersionDeleted is { } __value66)
            {
                volumeVersionDeleted?.Invoke(__value66);
            }
            else if (VolumeVersionRestored is { } __value67)
            {
                volumeVersionRestored?.Invoke(__value67);
            }
            else if (VolumeTagSet is { } __value68)
            {
                volumeTagSet?.Invoke(__value68);
            }
            else if (VolumeTagDeleted is { } __value69)
            {
                volumeTagDeleted?.Invoke(__value69);
            }
            else if (VolumeUpdated is { } __value70)
            {
                volumeUpdated?.Invoke(__value70);
            }
            else if (VolumeSyncCreated is { } __value71)
            {
                volumeSyncCreated?.Invoke(__value71);
            }
            else if (VolumeSyncCanceled is { } __value72)
            {
                volumeSyncCanceled?.Invoke(__value72);
            }
            else if (TrainingProjectCreated is { } __value73)
            {
                trainingProjectCreated?.Invoke(__value73);
            }
            else if (TrainingProjectDeleted is { } __value74)
            {
                trainingProjectDeleted?.Invoke(__value74);
            }
            else if (TrainingJobCreated is { } __value75)
            {
                trainingJobCreated?.Invoke(__value75);
            }
            else if (TrainingJobStopped is { } __value76)
            {
                trainingJobStopped?.Invoke(__value76);
            }
            else if (TrainingJobDeleted is { } __value77)
            {
                trainingJobDeleted?.Invoke(__value77);
            }
            else if (TrainingJobUpdated is { } __value78)
            {
                trainingJobUpdated?.Invoke(__value78);
            }
            else if (TrainingJobArtifactsDownloaded is { } __value79)
            {
                trainingJobArtifactsDownloaded?.Invoke(__value79);
            }
            else if (TrainingJobInteractiveSessionStarted is { } __value80)
            {
                trainingJobInteractiveSessionStarted?.Invoke(__value80);
            }
            else if (TrainingJobCheckpointTtlUpdated is { } __value81)
            {
                trainingJobCheckpointTtlUpdated?.Invoke(__value81);
            }
            else if (LoopsCheckpointTtlUpdated is { } __value82)
            {
                loopsCheckpointTtlUpdated?.Invoke(__value82);
            }
            else if (TrainingJobCheckpointDeleted is { } __value83)
            {
                trainingJobCheckpointDeleted?.Invoke(__value83);
            }
            else if (LoopsCheckpointDeleted is { } __value84)
            {
                loopsCheckpointDeleted?.Invoke(__value84);
            }
            else if (TrainingJobCheckpointDeployed is { } __value85)
            {
                trainingJobCheckpointDeployed?.Invoke(__value85);
            }
            else if (LoopsCheckpointDeployed is { } __value86)
            {
                loopsCheckpointDeployed?.Invoke(__value86);
            }
            else if (LoopsRunCreated is { } __value87)
            {
                loopsRunCreated?.Invoke(__value87);
            }
            else if (LoopsRunDeactivated is { } __value88)
            {
                loopsRunDeactivated?.Invoke(__value88);
            }
            else if (LoopsSamplerCreated is { } __value89)
            {
                loopsSamplerCreated?.Invoke(__value89);
            }
            else if (LoopsSamplerDeactivated is { } __value90)
            {
                loopsSamplerDeactivated?.Invoke(__value90);
            }
            else if (LoopsRunRenamed is { } __value91)
            {
                loopsRunRenamed?.Invoke(__value91);
            }
            else if (LoopsRunDeleted is { } __value92)
            {
                loopsRunDeleted?.Invoke(__value92);
            }
            else if (TeamTrainingGpuCapacityUpdated is { } __value93)
            {
                teamTrainingGpuCapacityUpdated?.Invoke(__value93);
            }
            else if (OrganizationCheckpointTtlPolicyUpdated is { } __value94)
            {
                organizationCheckpointTtlPolicyUpdated?.Invoke(__value94);
            }
            else if (TelemetryExportCreated is { } __value95)
            {
                telemetryExportCreated?.Invoke(__value95);
            }
            else if (TelemetryExportUpdated is { } __value96)
            {
                telemetryExportUpdated?.Invoke(__value96);
            }
            else if (TelemetryExportDeleted is { } __value97)
            {
                telemetryExportDeleted?.Invoke(__value97);
            }
            else if (ServiceAccountCreated is { } __value98)
            {
                serviceAccountCreated?.Invoke(__value98);
            }
            else if (ServiceAccountUpdated is { } __value99)
            {
                serviceAccountUpdated?.Invoke(__value99);
            }
            else if (ServiceAccountDeleted is { } __value100)
            {
                serviceAccountDeleted?.Invoke(__value100);
            }
            else if (IdentityProviderCreated is { } __value101)
            {
                identityProviderCreated?.Invoke(__value101);
            }
            else if (IdentityProviderUpdated is { } __value102)
            {
                identityProviderUpdated?.Invoke(__value102);
            }
            else if (IdentityProviderDeleted is { } __value103)
            {
                identityProviderDeleted?.Invoke(__value103);
            }
            else if (TrustRuleCreated is { } __value104)
            {
                trustRuleCreated?.Invoke(__value104);
            }
            else if (TrustRuleUpdated is { } __value105)
            {
                trustRuleUpdated?.Invoke(__value105);
            }
            else if (TrustRuleDeleted is { } __value106)
            {
                trustRuleDeleted?.Invoke(__value106);
            }
            else if (CustomRoleCreated is { } __value107)
            {
                customRoleCreated?.Invoke(__value107);
            }
            else if (CustomRoleUpdated is { } __value108)
            {
                customRoleUpdated?.Invoke(__value108);
            }
            else if (CustomRoleDeleted is { } __value109)
            {
                customRoleDeleted?.Invoke(__value109);
            }
            else if (RoleAssignmentCreated is { } __value110)
            {
                roleAssignmentCreated?.Invoke(__value110);
            }
            else if (RoleAssignmentDeleted is { } __value111)
            {
                roleAssignmentDeleted?.Invoke(__value111);
            }
            else if (OrganizationAccessSettingsUpdated is { } __value112)
            {
                organizationAccessSettingsUpdated?.Invoke(__value112);
            }
            else if (OrganizationDefaultRolesUpdated is { } __value113)
            {
                organizationDefaultRolesUpdated?.Invoke(__value113);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Baseten.AuditLogEventModelDeployedV1>? modelDeployed = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentActivatedV1>? modelDeploymentActivated = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentDeactivatedV1>? modelDeploymentDeactivated = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentRetriedV1>? modelDeploymentRetried = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentPromotedV1>? modelDeploymentPromoted = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1>? modelDeploymentAutoscalingSettingsChanged = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1>? modelDeploymentRequestBackpressureSettingsChanged = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1>? modelDeploymentInstanceTypeChanged = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeploymentDeletedV1>? modelDeploymentDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventModelDeletedV1>? modelDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventModelRenamedV1>? modelRenamed = null,
            global::System.Action<global::Baseten.AuditLogEventChainDeployedV1>? chainDeployed = null,
            global::System.Action<global::Baseten.AuditLogEventChainDeploymentActivatedV1>? chainDeploymentActivated = null,
            global::System.Action<global::Baseten.AuditLogEventChainDeploymentDeactivatedV1>? chainDeploymentDeactivated = null,
            global::System.Action<global::Baseten.AuditLogEventChainDeploymentPromotedV1>? chainDeploymentPromoted = null,
            global::System.Action<global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1>? chainletAutoscalingSettingsChanged = null,
            global::System.Action<global::Baseten.AuditLogEventChainletInstanceTypeChangedV1>? chainletInstanceTypeChanged = null,
            global::System.Action<global::Baseten.AuditLogEventChainDeploymentDeletedV1>? chainDeploymentDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventChainDeletedV1>? chainDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventChainEnvironmentCreatedV1>? chainEnvironmentCreated = null,
            global::System.Action<global::Baseten.AuditLogEventChainEnvironmentUpdatedV1>? chainEnvironmentUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventSecretUpdatedV1>? secretUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventSecretDeletedV1>? secretDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventApiKeyCreatedV1>? apiKeyCreated = null,
            global::System.Action<global::Baseten.AuditLogEventApiKeyDeletedV1>? apiKeyDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1>? apiKeyLifetimeLimitsUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1>? organizationApiKeySettingsUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1>? organizationIpAllowlistUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1>? teamIpAllowlistUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventGatewayEndpointCreatedV1>? gatewayEndpointCreated = null,
            global::System.Action<global::Baseten.AuditLogEventGatewayEndpointUpdatedV1>? gatewayEndpointUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventGatewayEndpointDeletedV1>? gatewayEndpointDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventProviderConnectionCreatedV1>? providerConnectionCreated = null,
            global::System.Action<global::Baseten.AuditLogEventProviderConnectionUpdatedV1>? providerConnectionUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventProviderConnectionDeletedV1>? providerConnectionDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventGridMachineUserCreatedV1>? gridMachineUserCreated = null,
            global::System.Action<global::Baseten.AuditLogEventGridMachineUserUpdatedV1>? gridMachineUserUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventGridMachineUserDeletedV1>? gridMachineUserDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventGridGuardrailCreatedV1>? gridGuardrailCreated = null,
            global::System.Action<global::Baseten.AuditLogEventGridGuardrailUpdatedV1>? gridGuardrailUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventGridGuardrailDeletedV1>? gridGuardrailDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventUserInvitedV1>? userInvited = null,
            global::System.Action<global::Baseten.AuditLogEventUserJoinedOrganizationV1>? userJoinedOrganization = null,
            global::System.Action<global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1>? webhookSigningSecretCreated = null,
            global::System.Action<global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1>? webhookSigningSecretRotated = null,
            global::System.Action<global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1>? webhookSigningSecretDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventUserRoleUpdatedV1>? userRoleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventUserTeamRoleUpdatedV1>? userTeamRoleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventUserRemovedFromTeamV1>? userRemovedFromTeam = null,
            global::System.Action<global::Baseten.AuditLogEventUserRemovedV1>? userRemoved = null,
            global::System.Action<global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1>? invitedUserRoleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1>? invitedUserTeamRoleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1>? invitedUserRemovedFromTeam = null,
            global::System.Action<global::Baseten.AuditLogEventInvitedUserRemovedV1>? invitedUserRemoved = null,
            global::System.Action<global::Baseten.AuditLogEventTeamCreatedV1>? teamCreated = null,
            global::System.Action<global::Baseten.AuditLogEventTeamUpdatedV1>? teamUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTeamDeletedV1>? teamDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1>? directoryGroupRoleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1>? requireGroupBasedAdminsEnabled = null,
            global::System.Action<global::Baseten.AuditLogEventEnvironmentCreatedV1>? environmentCreated = null,
            global::System.Action<global::Baseten.AuditLogEventEnvironmentUpdatedV1>? environmentUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventEnvironmentDeletedV1>? environmentDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventReplicaTerminatedV1>? replicaTerminated = null,
            global::System.Action<global::Baseten.AuditLogEventModelPromotionControlActionV1>? modelPromotionControlAction = null,
            global::System.Action<global::Baseten.AuditLogEventSshCertificateSignedV1>? sshCertificateSigned = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeDeletedV1>? volumeDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeVersionDeletedV1>? volumeVersionDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeVersionRestoredV1>? volumeVersionRestored = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeTagSetV1>? volumeTagSet = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeTagDeletedV1>? volumeTagDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeUpdatedV1>? volumeUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeSyncCreatedV1>? volumeSyncCreated = null,
            global::System.Action<global::Baseten.AuditLogEventVolumeSyncCanceledV1>? volumeSyncCanceled = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingProjectCreatedV1>? trainingProjectCreated = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingProjectDeletedV1>? trainingProjectDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobCreatedV1>? trainingJobCreated = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobStoppedV1>? trainingJobStopped = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobDeletedV1>? trainingJobDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobUpdatedV1>? trainingJobUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1>? trainingJobArtifactsDownloaded = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1>? trainingJobInteractiveSessionStarted = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1>? trainingJobCheckpointTtlUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1>? loopsCheckpointTtlUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1>? trainingJobCheckpointDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsCheckpointDeletedV1>? loopsCheckpointDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1>? trainingJobCheckpointDeployed = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsCheckpointDeployedV1>? loopsCheckpointDeployed = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsRunCreatedV1>? loopsRunCreated = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsRunDeactivatedV1>? loopsRunDeactivated = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsSamplerCreatedV1>? loopsSamplerCreated = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1>? loopsSamplerDeactivated = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsRunRenamedV1>? loopsRunRenamed = null,
            global::System.Action<global::Baseten.AuditLogEventLoopsRunDeletedV1>? loopsRunDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1>? teamTrainingGpuCapacityUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1>? organizationCheckpointTtlPolicyUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTelemetryExportCreatedV1>? telemetryExportCreated = null,
            global::System.Action<global::Baseten.AuditLogEventTelemetryExportUpdatedV1>? telemetryExportUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTelemetryExportDeletedV1>? telemetryExportDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventServiceAccountCreatedV1>? serviceAccountCreated = null,
            global::System.Action<global::Baseten.AuditLogEventServiceAccountUpdatedV1>? serviceAccountUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventServiceAccountDeletedV1>? serviceAccountDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventIdentityProviderCreatedV1>? identityProviderCreated = null,
            global::System.Action<global::Baseten.AuditLogEventIdentityProviderUpdatedV1>? identityProviderUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventIdentityProviderDeletedV1>? identityProviderDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventTrustRuleCreatedV1>? trustRuleCreated = null,
            global::System.Action<global::Baseten.AuditLogEventTrustRuleUpdatedV1>? trustRuleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventTrustRuleDeletedV1>? trustRuleDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventCustomRoleCreatedV1>? customRoleCreated = null,
            global::System.Action<global::Baseten.AuditLogEventCustomRoleUpdatedV1>? customRoleUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventCustomRoleDeletedV1>? customRoleDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventRoleAssignmentCreatedV1>? roleAssignmentCreated = null,
            global::System.Action<global::Baseten.AuditLogEventRoleAssignmentDeletedV1>? roleAssignmentDeleted = null,
            global::System.Action<global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1>? organizationAccessSettingsUpdated = null,
            global::System.Action<global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1>? organizationDefaultRolesUpdated = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ModelDeployed is { } __value0)
            {
                modelDeployed?.Invoke(__value0);
            }
            else if (ModelDeploymentActivated is { } __value1)
            {
                modelDeploymentActivated?.Invoke(__value1);
            }
            else if (ModelDeploymentDeactivated is { } __value2)
            {
                modelDeploymentDeactivated?.Invoke(__value2);
            }
            else if (ModelDeploymentRetried is { } __value3)
            {
                modelDeploymentRetried?.Invoke(__value3);
            }
            else if (ModelDeploymentPromoted is { } __value4)
            {
                modelDeploymentPromoted?.Invoke(__value4);
            }
            else if (ModelDeploymentAutoscalingSettingsChanged is { } __value5)
            {
                modelDeploymentAutoscalingSettingsChanged?.Invoke(__value5);
            }
            else if (ModelDeploymentRequestBackpressureSettingsChanged is { } __value6)
            {
                modelDeploymentRequestBackpressureSettingsChanged?.Invoke(__value6);
            }
            else if (ModelDeploymentInstanceTypeChanged is { } __value7)
            {
                modelDeploymentInstanceTypeChanged?.Invoke(__value7);
            }
            else if (ModelDeploymentDeleted is { } __value8)
            {
                modelDeploymentDeleted?.Invoke(__value8);
            }
            else if (ModelDeleted is { } __value9)
            {
                modelDeleted?.Invoke(__value9);
            }
            else if (ModelRenamed is { } __value10)
            {
                modelRenamed?.Invoke(__value10);
            }
            else if (ChainDeployed is { } __value11)
            {
                chainDeployed?.Invoke(__value11);
            }
            else if (ChainDeploymentActivated is { } __value12)
            {
                chainDeploymentActivated?.Invoke(__value12);
            }
            else if (ChainDeploymentDeactivated is { } __value13)
            {
                chainDeploymentDeactivated?.Invoke(__value13);
            }
            else if (ChainDeploymentPromoted is { } __value14)
            {
                chainDeploymentPromoted?.Invoke(__value14);
            }
            else if (ChainletAutoscalingSettingsChanged is { } __value15)
            {
                chainletAutoscalingSettingsChanged?.Invoke(__value15);
            }
            else if (ChainletInstanceTypeChanged is { } __value16)
            {
                chainletInstanceTypeChanged?.Invoke(__value16);
            }
            else if (ChainDeploymentDeleted is { } __value17)
            {
                chainDeploymentDeleted?.Invoke(__value17);
            }
            else if (ChainDeleted is { } __value18)
            {
                chainDeleted?.Invoke(__value18);
            }
            else if (ChainEnvironmentCreated is { } __value19)
            {
                chainEnvironmentCreated?.Invoke(__value19);
            }
            else if (ChainEnvironmentUpdated is { } __value20)
            {
                chainEnvironmentUpdated?.Invoke(__value20);
            }
            else if (SecretUpdated is { } __value21)
            {
                secretUpdated?.Invoke(__value21);
            }
            else if (SecretDeleted is { } __value22)
            {
                secretDeleted?.Invoke(__value22);
            }
            else if (ApiKeyCreated is { } __value23)
            {
                apiKeyCreated?.Invoke(__value23);
            }
            else if (ApiKeyDeleted is { } __value24)
            {
                apiKeyDeleted?.Invoke(__value24);
            }
            else if (ApiKeyLifetimeLimitsUpdated is { } __value25)
            {
                apiKeyLifetimeLimitsUpdated?.Invoke(__value25);
            }
            else if (OrganizationApiKeySettingsUpdated is { } __value26)
            {
                organizationApiKeySettingsUpdated?.Invoke(__value26);
            }
            else if (OrganizationIpAllowlistUpdated is { } __value27)
            {
                organizationIpAllowlistUpdated?.Invoke(__value27);
            }
            else if (TeamIpAllowlistUpdated is { } __value28)
            {
                teamIpAllowlistUpdated?.Invoke(__value28);
            }
            else if (GatewayEndpointCreated is { } __value29)
            {
                gatewayEndpointCreated?.Invoke(__value29);
            }
            else if (GatewayEndpointUpdated is { } __value30)
            {
                gatewayEndpointUpdated?.Invoke(__value30);
            }
            else if (GatewayEndpointDeleted is { } __value31)
            {
                gatewayEndpointDeleted?.Invoke(__value31);
            }
            else if (ProviderConnectionCreated is { } __value32)
            {
                providerConnectionCreated?.Invoke(__value32);
            }
            else if (ProviderConnectionUpdated is { } __value33)
            {
                providerConnectionUpdated?.Invoke(__value33);
            }
            else if (ProviderConnectionDeleted is { } __value34)
            {
                providerConnectionDeleted?.Invoke(__value34);
            }
            else if (GridMachineUserCreated is { } __value35)
            {
                gridMachineUserCreated?.Invoke(__value35);
            }
            else if (GridMachineUserUpdated is { } __value36)
            {
                gridMachineUserUpdated?.Invoke(__value36);
            }
            else if (GridMachineUserDeleted is { } __value37)
            {
                gridMachineUserDeleted?.Invoke(__value37);
            }
            else if (GridGuardrailCreated is { } __value38)
            {
                gridGuardrailCreated?.Invoke(__value38);
            }
            else if (GridGuardrailUpdated is { } __value39)
            {
                gridGuardrailUpdated?.Invoke(__value39);
            }
            else if (GridGuardrailDeleted is { } __value40)
            {
                gridGuardrailDeleted?.Invoke(__value40);
            }
            else if (UserInvited is { } __value41)
            {
                userInvited?.Invoke(__value41);
            }
            else if (UserJoinedOrganization is { } __value42)
            {
                userJoinedOrganization?.Invoke(__value42);
            }
            else if (WebhookSigningSecretCreated is { } __value43)
            {
                webhookSigningSecretCreated?.Invoke(__value43);
            }
            else if (WebhookSigningSecretRotated is { } __value44)
            {
                webhookSigningSecretRotated?.Invoke(__value44);
            }
            else if (WebhookSigningSecretDeleted is { } __value45)
            {
                webhookSigningSecretDeleted?.Invoke(__value45);
            }
            else if (UserRoleUpdated is { } __value46)
            {
                userRoleUpdated?.Invoke(__value46);
            }
            else if (UserTeamRoleUpdated is { } __value47)
            {
                userTeamRoleUpdated?.Invoke(__value47);
            }
            else if (UserRemovedFromTeam is { } __value48)
            {
                userRemovedFromTeam?.Invoke(__value48);
            }
            else if (UserRemoved is { } __value49)
            {
                userRemoved?.Invoke(__value49);
            }
            else if (InvitedUserRoleUpdated is { } __value50)
            {
                invitedUserRoleUpdated?.Invoke(__value50);
            }
            else if (InvitedUserTeamRoleUpdated is { } __value51)
            {
                invitedUserTeamRoleUpdated?.Invoke(__value51);
            }
            else if (InvitedUserRemovedFromTeam is { } __value52)
            {
                invitedUserRemovedFromTeam?.Invoke(__value52);
            }
            else if (InvitedUserRemoved is { } __value53)
            {
                invitedUserRemoved?.Invoke(__value53);
            }
            else if (TeamCreated is { } __value54)
            {
                teamCreated?.Invoke(__value54);
            }
            else if (TeamUpdated is { } __value55)
            {
                teamUpdated?.Invoke(__value55);
            }
            else if (TeamDeleted is { } __value56)
            {
                teamDeleted?.Invoke(__value56);
            }
            else if (DirectoryGroupRoleUpdated is { } __value57)
            {
                directoryGroupRoleUpdated?.Invoke(__value57);
            }
            else if (RequireGroupBasedAdminsEnabled is { } __value58)
            {
                requireGroupBasedAdminsEnabled?.Invoke(__value58);
            }
            else if (EnvironmentCreated is { } __value59)
            {
                environmentCreated?.Invoke(__value59);
            }
            else if (EnvironmentUpdated is { } __value60)
            {
                environmentUpdated?.Invoke(__value60);
            }
            else if (EnvironmentDeleted is { } __value61)
            {
                environmentDeleted?.Invoke(__value61);
            }
            else if (ReplicaTerminated is { } __value62)
            {
                replicaTerminated?.Invoke(__value62);
            }
            else if (ModelPromotionControlAction is { } __value63)
            {
                modelPromotionControlAction?.Invoke(__value63);
            }
            else if (SshCertificateSigned is { } __value64)
            {
                sshCertificateSigned?.Invoke(__value64);
            }
            else if (VolumeDeleted is { } __value65)
            {
                volumeDeleted?.Invoke(__value65);
            }
            else if (VolumeVersionDeleted is { } __value66)
            {
                volumeVersionDeleted?.Invoke(__value66);
            }
            else if (VolumeVersionRestored is { } __value67)
            {
                volumeVersionRestored?.Invoke(__value67);
            }
            else if (VolumeTagSet is { } __value68)
            {
                volumeTagSet?.Invoke(__value68);
            }
            else if (VolumeTagDeleted is { } __value69)
            {
                volumeTagDeleted?.Invoke(__value69);
            }
            else if (VolumeUpdated is { } __value70)
            {
                volumeUpdated?.Invoke(__value70);
            }
            else if (VolumeSyncCreated is { } __value71)
            {
                volumeSyncCreated?.Invoke(__value71);
            }
            else if (VolumeSyncCanceled is { } __value72)
            {
                volumeSyncCanceled?.Invoke(__value72);
            }
            else if (TrainingProjectCreated is { } __value73)
            {
                trainingProjectCreated?.Invoke(__value73);
            }
            else if (TrainingProjectDeleted is { } __value74)
            {
                trainingProjectDeleted?.Invoke(__value74);
            }
            else if (TrainingJobCreated is { } __value75)
            {
                trainingJobCreated?.Invoke(__value75);
            }
            else if (TrainingJobStopped is { } __value76)
            {
                trainingJobStopped?.Invoke(__value76);
            }
            else if (TrainingJobDeleted is { } __value77)
            {
                trainingJobDeleted?.Invoke(__value77);
            }
            else if (TrainingJobUpdated is { } __value78)
            {
                trainingJobUpdated?.Invoke(__value78);
            }
            else if (TrainingJobArtifactsDownloaded is { } __value79)
            {
                trainingJobArtifactsDownloaded?.Invoke(__value79);
            }
            else if (TrainingJobInteractiveSessionStarted is { } __value80)
            {
                trainingJobInteractiveSessionStarted?.Invoke(__value80);
            }
            else if (TrainingJobCheckpointTtlUpdated is { } __value81)
            {
                trainingJobCheckpointTtlUpdated?.Invoke(__value81);
            }
            else if (LoopsCheckpointTtlUpdated is { } __value82)
            {
                loopsCheckpointTtlUpdated?.Invoke(__value82);
            }
            else if (TrainingJobCheckpointDeleted is { } __value83)
            {
                trainingJobCheckpointDeleted?.Invoke(__value83);
            }
            else if (LoopsCheckpointDeleted is { } __value84)
            {
                loopsCheckpointDeleted?.Invoke(__value84);
            }
            else if (TrainingJobCheckpointDeployed is { } __value85)
            {
                trainingJobCheckpointDeployed?.Invoke(__value85);
            }
            else if (LoopsCheckpointDeployed is { } __value86)
            {
                loopsCheckpointDeployed?.Invoke(__value86);
            }
            else if (LoopsRunCreated is { } __value87)
            {
                loopsRunCreated?.Invoke(__value87);
            }
            else if (LoopsRunDeactivated is { } __value88)
            {
                loopsRunDeactivated?.Invoke(__value88);
            }
            else if (LoopsSamplerCreated is { } __value89)
            {
                loopsSamplerCreated?.Invoke(__value89);
            }
            else if (LoopsSamplerDeactivated is { } __value90)
            {
                loopsSamplerDeactivated?.Invoke(__value90);
            }
            else if (LoopsRunRenamed is { } __value91)
            {
                loopsRunRenamed?.Invoke(__value91);
            }
            else if (LoopsRunDeleted is { } __value92)
            {
                loopsRunDeleted?.Invoke(__value92);
            }
            else if (TeamTrainingGpuCapacityUpdated is { } __value93)
            {
                teamTrainingGpuCapacityUpdated?.Invoke(__value93);
            }
            else if (OrganizationCheckpointTtlPolicyUpdated is { } __value94)
            {
                organizationCheckpointTtlPolicyUpdated?.Invoke(__value94);
            }
            else if (TelemetryExportCreated is { } __value95)
            {
                telemetryExportCreated?.Invoke(__value95);
            }
            else if (TelemetryExportUpdated is { } __value96)
            {
                telemetryExportUpdated?.Invoke(__value96);
            }
            else if (TelemetryExportDeleted is { } __value97)
            {
                telemetryExportDeleted?.Invoke(__value97);
            }
            else if (ServiceAccountCreated is { } __value98)
            {
                serviceAccountCreated?.Invoke(__value98);
            }
            else if (ServiceAccountUpdated is { } __value99)
            {
                serviceAccountUpdated?.Invoke(__value99);
            }
            else if (ServiceAccountDeleted is { } __value100)
            {
                serviceAccountDeleted?.Invoke(__value100);
            }
            else if (IdentityProviderCreated is { } __value101)
            {
                identityProviderCreated?.Invoke(__value101);
            }
            else if (IdentityProviderUpdated is { } __value102)
            {
                identityProviderUpdated?.Invoke(__value102);
            }
            else if (IdentityProviderDeleted is { } __value103)
            {
                identityProviderDeleted?.Invoke(__value103);
            }
            else if (TrustRuleCreated is { } __value104)
            {
                trustRuleCreated?.Invoke(__value104);
            }
            else if (TrustRuleUpdated is { } __value105)
            {
                trustRuleUpdated?.Invoke(__value105);
            }
            else if (TrustRuleDeleted is { } __value106)
            {
                trustRuleDeleted?.Invoke(__value106);
            }
            else if (CustomRoleCreated is { } __value107)
            {
                customRoleCreated?.Invoke(__value107);
            }
            else if (CustomRoleUpdated is { } __value108)
            {
                customRoleUpdated?.Invoke(__value108);
            }
            else if (CustomRoleDeleted is { } __value109)
            {
                customRoleDeleted?.Invoke(__value109);
            }
            else if (RoleAssignmentCreated is { } __value110)
            {
                roleAssignmentCreated?.Invoke(__value110);
            }
            else if (RoleAssignmentDeleted is { } __value111)
            {
                roleAssignmentDeleted?.Invoke(__value111);
            }
            else if (OrganizationAccessSettingsUpdated is { } __value112)
            {
                organizationAccessSettingsUpdated?.Invoke(__value112);
            }
            else if (OrganizationDefaultRolesUpdated is { } __value113)
            {
                organizationDefaultRolesUpdated?.Invoke(__value113);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ModelDeployed,
                typeof(global::Baseten.AuditLogEventModelDeployedV1),
                ModelDeploymentActivated,
                typeof(global::Baseten.AuditLogEventModelDeploymentActivatedV1),
                ModelDeploymentDeactivated,
                typeof(global::Baseten.AuditLogEventModelDeploymentDeactivatedV1),
                ModelDeploymentRetried,
                typeof(global::Baseten.AuditLogEventModelDeploymentRetriedV1),
                ModelDeploymentPromoted,
                typeof(global::Baseten.AuditLogEventModelDeploymentPromotedV1),
                ModelDeploymentAutoscalingSettingsChanged,
                typeof(global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1),
                ModelDeploymentRequestBackpressureSettingsChanged,
                typeof(global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1),
                ModelDeploymentInstanceTypeChanged,
                typeof(global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1),
                ModelDeploymentDeleted,
                typeof(global::Baseten.AuditLogEventModelDeploymentDeletedV1),
                ModelDeleted,
                typeof(global::Baseten.AuditLogEventModelDeletedV1),
                ModelRenamed,
                typeof(global::Baseten.AuditLogEventModelRenamedV1),
                ChainDeployed,
                typeof(global::Baseten.AuditLogEventChainDeployedV1),
                ChainDeploymentActivated,
                typeof(global::Baseten.AuditLogEventChainDeploymentActivatedV1),
                ChainDeploymentDeactivated,
                typeof(global::Baseten.AuditLogEventChainDeploymentDeactivatedV1),
                ChainDeploymentPromoted,
                typeof(global::Baseten.AuditLogEventChainDeploymentPromotedV1),
                ChainletAutoscalingSettingsChanged,
                typeof(global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1),
                ChainletInstanceTypeChanged,
                typeof(global::Baseten.AuditLogEventChainletInstanceTypeChangedV1),
                ChainDeploymentDeleted,
                typeof(global::Baseten.AuditLogEventChainDeploymentDeletedV1),
                ChainDeleted,
                typeof(global::Baseten.AuditLogEventChainDeletedV1),
                ChainEnvironmentCreated,
                typeof(global::Baseten.AuditLogEventChainEnvironmentCreatedV1),
                ChainEnvironmentUpdated,
                typeof(global::Baseten.AuditLogEventChainEnvironmentUpdatedV1),
                SecretUpdated,
                typeof(global::Baseten.AuditLogEventSecretUpdatedV1),
                SecretDeleted,
                typeof(global::Baseten.AuditLogEventSecretDeletedV1),
                ApiKeyCreated,
                typeof(global::Baseten.AuditLogEventApiKeyCreatedV1),
                ApiKeyDeleted,
                typeof(global::Baseten.AuditLogEventApiKeyDeletedV1),
                ApiKeyLifetimeLimitsUpdated,
                typeof(global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1),
                OrganizationApiKeySettingsUpdated,
                typeof(global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1),
                OrganizationIpAllowlistUpdated,
                typeof(global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1),
                TeamIpAllowlistUpdated,
                typeof(global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1),
                GatewayEndpointCreated,
                typeof(global::Baseten.AuditLogEventGatewayEndpointCreatedV1),
                GatewayEndpointUpdated,
                typeof(global::Baseten.AuditLogEventGatewayEndpointUpdatedV1),
                GatewayEndpointDeleted,
                typeof(global::Baseten.AuditLogEventGatewayEndpointDeletedV1),
                ProviderConnectionCreated,
                typeof(global::Baseten.AuditLogEventProviderConnectionCreatedV1),
                ProviderConnectionUpdated,
                typeof(global::Baseten.AuditLogEventProviderConnectionUpdatedV1),
                ProviderConnectionDeleted,
                typeof(global::Baseten.AuditLogEventProviderConnectionDeletedV1),
                GridMachineUserCreated,
                typeof(global::Baseten.AuditLogEventGridMachineUserCreatedV1),
                GridMachineUserUpdated,
                typeof(global::Baseten.AuditLogEventGridMachineUserUpdatedV1),
                GridMachineUserDeleted,
                typeof(global::Baseten.AuditLogEventGridMachineUserDeletedV1),
                GridGuardrailCreated,
                typeof(global::Baseten.AuditLogEventGridGuardrailCreatedV1),
                GridGuardrailUpdated,
                typeof(global::Baseten.AuditLogEventGridGuardrailUpdatedV1),
                GridGuardrailDeleted,
                typeof(global::Baseten.AuditLogEventGridGuardrailDeletedV1),
                UserInvited,
                typeof(global::Baseten.AuditLogEventUserInvitedV1),
                UserJoinedOrganization,
                typeof(global::Baseten.AuditLogEventUserJoinedOrganizationV1),
                WebhookSigningSecretCreated,
                typeof(global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1),
                WebhookSigningSecretRotated,
                typeof(global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1),
                WebhookSigningSecretDeleted,
                typeof(global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1),
                UserRoleUpdated,
                typeof(global::Baseten.AuditLogEventUserRoleUpdatedV1),
                UserTeamRoleUpdated,
                typeof(global::Baseten.AuditLogEventUserTeamRoleUpdatedV1),
                UserRemovedFromTeam,
                typeof(global::Baseten.AuditLogEventUserRemovedFromTeamV1),
                UserRemoved,
                typeof(global::Baseten.AuditLogEventUserRemovedV1),
                InvitedUserRoleUpdated,
                typeof(global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1),
                InvitedUserTeamRoleUpdated,
                typeof(global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1),
                InvitedUserRemovedFromTeam,
                typeof(global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1),
                InvitedUserRemoved,
                typeof(global::Baseten.AuditLogEventInvitedUserRemovedV1),
                TeamCreated,
                typeof(global::Baseten.AuditLogEventTeamCreatedV1),
                TeamUpdated,
                typeof(global::Baseten.AuditLogEventTeamUpdatedV1),
                TeamDeleted,
                typeof(global::Baseten.AuditLogEventTeamDeletedV1),
                DirectoryGroupRoleUpdated,
                typeof(global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1),
                RequireGroupBasedAdminsEnabled,
                typeof(global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1),
                EnvironmentCreated,
                typeof(global::Baseten.AuditLogEventEnvironmentCreatedV1),
                EnvironmentUpdated,
                typeof(global::Baseten.AuditLogEventEnvironmentUpdatedV1),
                EnvironmentDeleted,
                typeof(global::Baseten.AuditLogEventEnvironmentDeletedV1),
                ReplicaTerminated,
                typeof(global::Baseten.AuditLogEventReplicaTerminatedV1),
                ModelPromotionControlAction,
                typeof(global::Baseten.AuditLogEventModelPromotionControlActionV1),
                SshCertificateSigned,
                typeof(global::Baseten.AuditLogEventSshCertificateSignedV1),
                VolumeDeleted,
                typeof(global::Baseten.AuditLogEventVolumeDeletedV1),
                VolumeVersionDeleted,
                typeof(global::Baseten.AuditLogEventVolumeVersionDeletedV1),
                VolumeVersionRestored,
                typeof(global::Baseten.AuditLogEventVolumeVersionRestoredV1),
                VolumeTagSet,
                typeof(global::Baseten.AuditLogEventVolumeTagSetV1),
                VolumeTagDeleted,
                typeof(global::Baseten.AuditLogEventVolumeTagDeletedV1),
                VolumeUpdated,
                typeof(global::Baseten.AuditLogEventVolumeUpdatedV1),
                VolumeSyncCreated,
                typeof(global::Baseten.AuditLogEventVolumeSyncCreatedV1),
                VolumeSyncCanceled,
                typeof(global::Baseten.AuditLogEventVolumeSyncCanceledV1),
                TrainingProjectCreated,
                typeof(global::Baseten.AuditLogEventTrainingProjectCreatedV1),
                TrainingProjectDeleted,
                typeof(global::Baseten.AuditLogEventTrainingProjectDeletedV1),
                TrainingJobCreated,
                typeof(global::Baseten.AuditLogEventTrainingJobCreatedV1),
                TrainingJobStopped,
                typeof(global::Baseten.AuditLogEventTrainingJobStoppedV1),
                TrainingJobDeleted,
                typeof(global::Baseten.AuditLogEventTrainingJobDeletedV1),
                TrainingJobUpdated,
                typeof(global::Baseten.AuditLogEventTrainingJobUpdatedV1),
                TrainingJobArtifactsDownloaded,
                typeof(global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1),
                TrainingJobInteractiveSessionStarted,
                typeof(global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1),
                TrainingJobCheckpointTtlUpdated,
                typeof(global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1),
                LoopsCheckpointTtlUpdated,
                typeof(global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1),
                TrainingJobCheckpointDeleted,
                typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1),
                LoopsCheckpointDeleted,
                typeof(global::Baseten.AuditLogEventLoopsCheckpointDeletedV1),
                TrainingJobCheckpointDeployed,
                typeof(global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1),
                LoopsCheckpointDeployed,
                typeof(global::Baseten.AuditLogEventLoopsCheckpointDeployedV1),
                LoopsRunCreated,
                typeof(global::Baseten.AuditLogEventLoopsRunCreatedV1),
                LoopsRunDeactivated,
                typeof(global::Baseten.AuditLogEventLoopsRunDeactivatedV1),
                LoopsSamplerCreated,
                typeof(global::Baseten.AuditLogEventLoopsSamplerCreatedV1),
                LoopsSamplerDeactivated,
                typeof(global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1),
                LoopsRunRenamed,
                typeof(global::Baseten.AuditLogEventLoopsRunRenamedV1),
                LoopsRunDeleted,
                typeof(global::Baseten.AuditLogEventLoopsRunDeletedV1),
                TeamTrainingGpuCapacityUpdated,
                typeof(global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1),
                OrganizationCheckpointTtlPolicyUpdated,
                typeof(global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1),
                TelemetryExportCreated,
                typeof(global::Baseten.AuditLogEventTelemetryExportCreatedV1),
                TelemetryExportUpdated,
                typeof(global::Baseten.AuditLogEventTelemetryExportUpdatedV1),
                TelemetryExportDeleted,
                typeof(global::Baseten.AuditLogEventTelemetryExportDeletedV1),
                ServiceAccountCreated,
                typeof(global::Baseten.AuditLogEventServiceAccountCreatedV1),
                ServiceAccountUpdated,
                typeof(global::Baseten.AuditLogEventServiceAccountUpdatedV1),
                ServiceAccountDeleted,
                typeof(global::Baseten.AuditLogEventServiceAccountDeletedV1),
                IdentityProviderCreated,
                typeof(global::Baseten.AuditLogEventIdentityProviderCreatedV1),
                IdentityProviderUpdated,
                typeof(global::Baseten.AuditLogEventIdentityProviderUpdatedV1),
                IdentityProviderDeleted,
                typeof(global::Baseten.AuditLogEventIdentityProviderDeletedV1),
                TrustRuleCreated,
                typeof(global::Baseten.AuditLogEventTrustRuleCreatedV1),
                TrustRuleUpdated,
                typeof(global::Baseten.AuditLogEventTrustRuleUpdatedV1),
                TrustRuleDeleted,
                typeof(global::Baseten.AuditLogEventTrustRuleDeletedV1),
                CustomRoleCreated,
                typeof(global::Baseten.AuditLogEventCustomRoleCreatedV1),
                CustomRoleUpdated,
                typeof(global::Baseten.AuditLogEventCustomRoleUpdatedV1),
                CustomRoleDeleted,
                typeof(global::Baseten.AuditLogEventCustomRoleDeletedV1),
                RoleAssignmentCreated,
                typeof(global::Baseten.AuditLogEventRoleAssignmentCreatedV1),
                RoleAssignmentDeleted,
                typeof(global::Baseten.AuditLogEventRoleAssignmentDeletedV1),
                OrganizationAccessSettingsUpdated,
                typeof(global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1),
                OrganizationDefaultRolesUpdated,
                typeof(global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(EventData other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeployedV1?>.Default.Equals(ModelDeployed, other.ModelDeployed) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentActivatedV1?>.Default.Equals(ModelDeploymentActivated, other.ModelDeploymentActivated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentDeactivatedV1?>.Default.Equals(ModelDeploymentDeactivated, other.ModelDeploymentDeactivated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentRetriedV1?>.Default.Equals(ModelDeploymentRetried, other.ModelDeploymentRetried) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentPromotedV1?>.Default.Equals(ModelDeploymentPromoted, other.ModelDeploymentPromoted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentAutoscalingSettingsChangedV1?>.Default.Equals(ModelDeploymentAutoscalingSettingsChanged, other.ModelDeploymentAutoscalingSettingsChanged) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentRequestBackpressureSettingsChangedV1?>.Default.Equals(ModelDeploymentRequestBackpressureSettingsChanged, other.ModelDeploymentRequestBackpressureSettingsChanged) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentInstanceTypeChangedV1?>.Default.Equals(ModelDeploymentInstanceTypeChanged, other.ModelDeploymentInstanceTypeChanged) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeploymentDeletedV1?>.Default.Equals(ModelDeploymentDeleted, other.ModelDeploymentDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelDeletedV1?>.Default.Equals(ModelDeleted, other.ModelDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelRenamedV1?>.Default.Equals(ModelRenamed, other.ModelRenamed) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainDeployedV1?>.Default.Equals(ChainDeployed, other.ChainDeployed) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainDeploymentActivatedV1?>.Default.Equals(ChainDeploymentActivated, other.ChainDeploymentActivated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainDeploymentDeactivatedV1?>.Default.Equals(ChainDeploymentDeactivated, other.ChainDeploymentDeactivated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainDeploymentPromotedV1?>.Default.Equals(ChainDeploymentPromoted, other.ChainDeploymentPromoted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainletAutoscalingSettingsChangedV1?>.Default.Equals(ChainletAutoscalingSettingsChanged, other.ChainletAutoscalingSettingsChanged) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainletInstanceTypeChangedV1?>.Default.Equals(ChainletInstanceTypeChanged, other.ChainletInstanceTypeChanged) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainDeploymentDeletedV1?>.Default.Equals(ChainDeploymentDeleted, other.ChainDeploymentDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainDeletedV1?>.Default.Equals(ChainDeleted, other.ChainDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainEnvironmentCreatedV1?>.Default.Equals(ChainEnvironmentCreated, other.ChainEnvironmentCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventChainEnvironmentUpdatedV1?>.Default.Equals(ChainEnvironmentUpdated, other.ChainEnvironmentUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventSecretUpdatedV1?>.Default.Equals(SecretUpdated, other.SecretUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventSecretDeletedV1?>.Default.Equals(SecretDeleted, other.SecretDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventApiKeyCreatedV1?>.Default.Equals(ApiKeyCreated, other.ApiKeyCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventApiKeyDeletedV1?>.Default.Equals(ApiKeyDeleted, other.ApiKeyDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventApiKeyLifetimeLimitsUpdatedV1?>.Default.Equals(ApiKeyLifetimeLimitsUpdated, other.ApiKeyLifetimeLimitsUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventOrganizationApiKeySettingsUpdatedV1?>.Default.Equals(OrganizationApiKeySettingsUpdated, other.OrganizationApiKeySettingsUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventOrganizationIpAllowlistUpdatedV1?>.Default.Equals(OrganizationIpAllowlistUpdated, other.OrganizationIpAllowlistUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTeamIpAllowlistUpdatedV1?>.Default.Equals(TeamIpAllowlistUpdated, other.TeamIpAllowlistUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGatewayEndpointCreatedV1?>.Default.Equals(GatewayEndpointCreated, other.GatewayEndpointCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGatewayEndpointUpdatedV1?>.Default.Equals(GatewayEndpointUpdated, other.GatewayEndpointUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGatewayEndpointDeletedV1?>.Default.Equals(GatewayEndpointDeleted, other.GatewayEndpointDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventProviderConnectionCreatedV1?>.Default.Equals(ProviderConnectionCreated, other.ProviderConnectionCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventProviderConnectionUpdatedV1?>.Default.Equals(ProviderConnectionUpdated, other.ProviderConnectionUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventProviderConnectionDeletedV1?>.Default.Equals(ProviderConnectionDeleted, other.ProviderConnectionDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGridMachineUserCreatedV1?>.Default.Equals(GridMachineUserCreated, other.GridMachineUserCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGridMachineUserUpdatedV1?>.Default.Equals(GridMachineUserUpdated, other.GridMachineUserUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGridMachineUserDeletedV1?>.Default.Equals(GridMachineUserDeleted, other.GridMachineUserDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGridGuardrailCreatedV1?>.Default.Equals(GridGuardrailCreated, other.GridGuardrailCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGridGuardrailUpdatedV1?>.Default.Equals(GridGuardrailUpdated, other.GridGuardrailUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventGridGuardrailDeletedV1?>.Default.Equals(GridGuardrailDeleted, other.GridGuardrailDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventUserInvitedV1?>.Default.Equals(UserInvited, other.UserInvited) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventUserJoinedOrganizationV1?>.Default.Equals(UserJoinedOrganization, other.UserJoinedOrganization) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventWebhookSigningSecretCreatedV1?>.Default.Equals(WebhookSigningSecretCreated, other.WebhookSigningSecretCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventWebhookSigningSecretRotatedV1?>.Default.Equals(WebhookSigningSecretRotated, other.WebhookSigningSecretRotated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventWebhookSigningSecretDeletedV1?>.Default.Equals(WebhookSigningSecretDeleted, other.WebhookSigningSecretDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventUserRoleUpdatedV1?>.Default.Equals(UserRoleUpdated, other.UserRoleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventUserTeamRoleUpdatedV1?>.Default.Equals(UserTeamRoleUpdated, other.UserTeamRoleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventUserRemovedFromTeamV1?>.Default.Equals(UserRemovedFromTeam, other.UserRemovedFromTeam) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventUserRemovedV1?>.Default.Equals(UserRemoved, other.UserRemoved) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventInvitedUserRoleUpdatedV1?>.Default.Equals(InvitedUserRoleUpdated, other.InvitedUserRoleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventInvitedUserTeamRoleUpdatedV1?>.Default.Equals(InvitedUserTeamRoleUpdated, other.InvitedUserTeamRoleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventInvitedUserRemovedFromTeamV1?>.Default.Equals(InvitedUserRemovedFromTeam, other.InvitedUserRemovedFromTeam) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventInvitedUserRemovedV1?>.Default.Equals(InvitedUserRemoved, other.InvitedUserRemoved) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTeamCreatedV1?>.Default.Equals(TeamCreated, other.TeamCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTeamUpdatedV1?>.Default.Equals(TeamUpdated, other.TeamUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTeamDeletedV1?>.Default.Equals(TeamDeleted, other.TeamDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventDirectoryGroupRoleUpdatedV1?>.Default.Equals(DirectoryGroupRoleUpdated, other.DirectoryGroupRoleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventRequireGroupBasedAdminsEnabledV1?>.Default.Equals(RequireGroupBasedAdminsEnabled, other.RequireGroupBasedAdminsEnabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventEnvironmentCreatedV1?>.Default.Equals(EnvironmentCreated, other.EnvironmentCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventEnvironmentUpdatedV1?>.Default.Equals(EnvironmentUpdated, other.EnvironmentUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventEnvironmentDeletedV1?>.Default.Equals(EnvironmentDeleted, other.EnvironmentDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventReplicaTerminatedV1?>.Default.Equals(ReplicaTerminated, other.ReplicaTerminated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventModelPromotionControlActionV1?>.Default.Equals(ModelPromotionControlAction, other.ModelPromotionControlAction) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventSshCertificateSignedV1?>.Default.Equals(SshCertificateSigned, other.SshCertificateSigned) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeDeletedV1?>.Default.Equals(VolumeDeleted, other.VolumeDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeVersionDeletedV1?>.Default.Equals(VolumeVersionDeleted, other.VolumeVersionDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeVersionRestoredV1?>.Default.Equals(VolumeVersionRestored, other.VolumeVersionRestored) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeTagSetV1?>.Default.Equals(VolumeTagSet, other.VolumeTagSet) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeTagDeletedV1?>.Default.Equals(VolumeTagDeleted, other.VolumeTagDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeUpdatedV1?>.Default.Equals(VolumeUpdated, other.VolumeUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeSyncCreatedV1?>.Default.Equals(VolumeSyncCreated, other.VolumeSyncCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventVolumeSyncCanceledV1?>.Default.Equals(VolumeSyncCanceled, other.VolumeSyncCanceled) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingProjectCreatedV1?>.Default.Equals(TrainingProjectCreated, other.TrainingProjectCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingProjectDeletedV1?>.Default.Equals(TrainingProjectDeleted, other.TrainingProjectDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobCreatedV1?>.Default.Equals(TrainingJobCreated, other.TrainingJobCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobStoppedV1?>.Default.Equals(TrainingJobStopped, other.TrainingJobStopped) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobDeletedV1?>.Default.Equals(TrainingJobDeleted, other.TrainingJobDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobUpdatedV1?>.Default.Equals(TrainingJobUpdated, other.TrainingJobUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobArtifactsDownloadedV1?>.Default.Equals(TrainingJobArtifactsDownloaded, other.TrainingJobArtifactsDownloaded) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobInteractiveSessionStartedV1?>.Default.Equals(TrainingJobInteractiveSessionStarted, other.TrainingJobInteractiveSessionStarted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobCheckpointTtlUpdatedV1?>.Default.Equals(TrainingJobCheckpointTtlUpdated, other.TrainingJobCheckpointTtlUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsCheckpointTtlUpdatedV1?>.Default.Equals(LoopsCheckpointTtlUpdated, other.LoopsCheckpointTtlUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobCheckpointDeletedV1?>.Default.Equals(TrainingJobCheckpointDeleted, other.TrainingJobCheckpointDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsCheckpointDeletedV1?>.Default.Equals(LoopsCheckpointDeleted, other.LoopsCheckpointDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrainingJobCheckpointDeployedV1?>.Default.Equals(TrainingJobCheckpointDeployed, other.TrainingJobCheckpointDeployed) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsCheckpointDeployedV1?>.Default.Equals(LoopsCheckpointDeployed, other.LoopsCheckpointDeployed) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsRunCreatedV1?>.Default.Equals(LoopsRunCreated, other.LoopsRunCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsRunDeactivatedV1?>.Default.Equals(LoopsRunDeactivated, other.LoopsRunDeactivated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsSamplerCreatedV1?>.Default.Equals(LoopsSamplerCreated, other.LoopsSamplerCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsSamplerDeactivatedV1?>.Default.Equals(LoopsSamplerDeactivated, other.LoopsSamplerDeactivated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsRunRenamedV1?>.Default.Equals(LoopsRunRenamed, other.LoopsRunRenamed) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventLoopsRunDeletedV1?>.Default.Equals(LoopsRunDeleted, other.LoopsRunDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTeamTrainingGpuCapacityUpdatedV1?>.Default.Equals(TeamTrainingGpuCapacityUpdated, other.TeamTrainingGpuCapacityUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventOrganizationCheckpointTtlPolicyUpdatedV1?>.Default.Equals(OrganizationCheckpointTtlPolicyUpdated, other.OrganizationCheckpointTtlPolicyUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTelemetryExportCreatedV1?>.Default.Equals(TelemetryExportCreated, other.TelemetryExportCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTelemetryExportUpdatedV1?>.Default.Equals(TelemetryExportUpdated, other.TelemetryExportUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTelemetryExportDeletedV1?>.Default.Equals(TelemetryExportDeleted, other.TelemetryExportDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventServiceAccountCreatedV1?>.Default.Equals(ServiceAccountCreated, other.ServiceAccountCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventServiceAccountUpdatedV1?>.Default.Equals(ServiceAccountUpdated, other.ServiceAccountUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventServiceAccountDeletedV1?>.Default.Equals(ServiceAccountDeleted, other.ServiceAccountDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventIdentityProviderCreatedV1?>.Default.Equals(IdentityProviderCreated, other.IdentityProviderCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventIdentityProviderUpdatedV1?>.Default.Equals(IdentityProviderUpdated, other.IdentityProviderUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventIdentityProviderDeletedV1?>.Default.Equals(IdentityProviderDeleted, other.IdentityProviderDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrustRuleCreatedV1?>.Default.Equals(TrustRuleCreated, other.TrustRuleCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrustRuleUpdatedV1?>.Default.Equals(TrustRuleUpdated, other.TrustRuleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventTrustRuleDeletedV1?>.Default.Equals(TrustRuleDeleted, other.TrustRuleDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventCustomRoleCreatedV1?>.Default.Equals(CustomRoleCreated, other.CustomRoleCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventCustomRoleUpdatedV1?>.Default.Equals(CustomRoleUpdated, other.CustomRoleUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventCustomRoleDeletedV1?>.Default.Equals(CustomRoleDeleted, other.CustomRoleDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventRoleAssignmentCreatedV1?>.Default.Equals(RoleAssignmentCreated, other.RoleAssignmentCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventRoleAssignmentDeletedV1?>.Default.Equals(RoleAssignmentDeleted, other.RoleAssignmentDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventOrganizationAccessSettingsUpdatedV1?>.Default.Equals(OrganizationAccessSettingsUpdated, other.OrganizationAccessSettingsUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.AuditLogEventOrganizationDefaultRolesUpdatedV1?>.Default.Equals(OrganizationDefaultRolesUpdated, other.OrganizationDefaultRolesUpdated)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(EventData obj1, EventData obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<EventData>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(EventData obj1, EventData obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is EventData o && Equals(o);
        }
    }
}

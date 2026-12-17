
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GridRouteV1
    {
        /// <summary>
        /// Stable route identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name to send in the inference request's `model` field. Unique within the team; immutable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Display label, defaulting to the route's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// The route's other names, one per purpose. Empty for routes created before aliases existed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aliases")]
        public global::System.Collections.Generic.IList<global::Baseten.GridRouteAliasV1>? Aliases { get; set; }

        /// <summary>
        /// Identifier of the owning team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Name of the owning team.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamName { get; set; }

        /// <summary>
        /// Short description of the route, empty when unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// Configured upstream target.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Baseten.JsonConverters.TargetJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.Target Target { get; set; }

        /// <summary>
        /// Fallback settings for the route. When any condition in a rule's `conditions` is met on `target`, the gateway enters that rule's `targets` waterfall: it tries `targets` in order, moving to the next one on any failure, until one succeeds. If all of them fail, the primary error is returned. UPSTREAM_ERROR is met by an upstream status of 400 or above.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallbacks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Baseten.GridRouteFallbacksV1 Fallbacks { get; set; }

        /// <summary>
        /// Resolved model metadata; for an intelligent route, the envelope of its servable models' metadata. Null when nothing is linked or the metadata has no supported API formats.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::Baseten.GridRouteMetadataV1? Metadata { get; set; }

        /// <summary>
        /// Base URL for inference requests using this route.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invoke_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InvokeUrl { get; set; }

        /// <summary>
        /// Creation time, ISO 8601.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GridRouteV1" /> class.
        /// </summary>
        /// <param name="id">
        /// Stable route identifier.
        /// </param>
        /// <param name="name">
        /// Name to send in the inference request's `model` field. Unique within the team; immutable.
        /// </param>
        /// <param name="displayName">
        /// Display label, defaulting to the route's name.
        /// </param>
        /// <param name="teamId">
        /// Identifier of the owning team.
        /// </param>
        /// <param name="teamName">
        /// Name of the owning team.
        /// </param>
        /// <param name="description">
        /// Short description of the route, empty when unset.
        /// </param>
        /// <param name="target">
        /// Configured upstream target.
        /// </param>
        /// <param name="fallbacks">
        /// Fallback settings for the route. When any condition in a rule's `conditions` is met on `target`, the gateway enters that rule's `targets` waterfall: it tries `targets` in order, moving to the next one on any failure, until one succeeds. If all of them fail, the primary error is returned. UPSTREAM_ERROR is met by an upstream status of 400 or above.
        /// </param>
        /// <param name="invokeUrl">
        /// Base URL for inference requests using this route.
        /// </param>
        /// <param name="createdAt">
        /// Creation time, ISO 8601.
        /// </param>
        /// <param name="aliases">
        /// The route's other names, one per purpose. Empty for routes created before aliases existed.
        /// </param>
        /// <param name="metadata">
        /// Resolved model metadata; for an intelligent route, the envelope of its servable models' metadata. Null when nothing is linked or the metadata has no supported API formats.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GridRouteV1(
            string id,
            string name,
            string displayName,
            string teamId,
            string teamName,
            string description,
            global::Baseten.Target target,
            global::Baseten.GridRouteFallbacksV1 fallbacks,
            string invokeUrl,
            global::System.DateTime createdAt,
            global::System.Collections.Generic.IList<global::Baseten.GridRouteAliasV1>? aliases,
            global::Baseten.GridRouteMetadataV1? metadata)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Aliases = aliases;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName ?? throw new global::System.ArgumentNullException(nameof(teamName));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Target = target;
            this.Fallbacks = fallbacks ?? throw new global::System.ArgumentNullException(nameof(fallbacks));
            this.Metadata = metadata;
            this.InvokeUrl = invokeUrl ?? throw new global::System.ArgumentNullException(nameof(invokeUrl));
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridRouteV1" /> class.
        /// </summary>
        public GridRouteV1()
        {
        }

    }
}
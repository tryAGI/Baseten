
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Request parameters for listing a team's users.
    /// </summary>
    public sealed partial class TeamUsersRequestV1
    {
        /// <summary>
        /// Opaque cursor returned by a previous page. Omit to fetch the first page.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        /// Maximum number of items to return.<br/>
        /// Default Value: 100
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// When true, lists only users given a team role directly, through team membership or a standard team role assigned for the entire team. Leaves out users whose access comes only from a directory group or from being an organization admin<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direct_only")]
        public bool? DirectOnly { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamUsersRequestV1" /> class.
        /// </summary>
        /// <param name="cursor">
        /// Opaque cursor returned by a previous page. Omit to fetch the first page.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="limit">
        /// Maximum number of items to return.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="directOnly">
        /// When true, lists only users given a team role directly, through team membership or a standard team role assigned for the entire team. Leaves out users whose access comes only from a directory group or from being an organization admin<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TeamUsersRequestV1(
            string? cursor,
            int? limit,
            bool? directOnly)
        {
            this.Cursor = cursor;
            this.Limit = limit;
            this.DirectOnly = directOnly;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamUsersRequestV1" /> class.
        /// </summary>
        public TeamUsersRequestV1()
        {
        }

    }
}
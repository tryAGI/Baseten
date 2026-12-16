
#nullable enable

namespace Baseten
{
    /// <summary>
    /// What happens to the role's assignments when it is deleted.
    /// </summary>
    public sealed partial class DeleteAccessRoleRequestV1
    {
        /// <summary>
        /// ID of a role of the same kind that takes over the role's assignments, with the same subjects and scopes. It can't be an admin role, and a team role must be available in every team the role is assigned in. Omit to delete the assignments with the role.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("replace_with_role_id")]
        public string? ReplaceWithRoleId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAccessRoleRequestV1" /> class.
        /// </summary>
        /// <param name="replaceWithRoleId">
        /// ID of a role of the same kind that takes over the role's assignments, with the same subjects and scopes. It can't be an admin role, and a team role must be available in every team the role is assigned in. Omit to delete the assignments with the role.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteAccessRoleRequestV1(
            string? replaceWithRoleId)
        {
            this.ReplaceWithRoleId = replaceWithRoleId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAccessRoleRequestV1" /> class.
        /// </summary>
        public DeleteAccessRoleRequestV1()
        {
        }

    }
}
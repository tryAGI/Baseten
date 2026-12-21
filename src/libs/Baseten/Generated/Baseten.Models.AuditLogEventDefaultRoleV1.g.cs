
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A role summary: a role new members start with, or a role an invitation grants. Not<br/>
    /// itself an event payload.
    /// </summary>
    public sealed partial class AuditLogEventDefaultRoleV1
    {
        /// <summary>
        /// ID of the role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RoleId { get; set; }

        /// <summary>
        /// Name of the role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RoleName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventDefaultRoleV1" /> class.
        /// </summary>
        /// <param name="roleId">
        /// ID of the role.
        /// </param>
        /// <param name="roleName">
        /// Name of the role.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogEventDefaultRoleV1(
            string roleId,
            string roleName)
        {
            this.RoleId = roleId ?? throw new global::System.ArgumentNullException(nameof(roleId));
            this.RoleName = roleName ?? throw new global::System.ArgumentNullException(nameof(roleName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogEventDefaultRoleV1" /> class.
        /// </summary>
        public AuditLogEventDefaultRoleV1()
        {
        }

    }
}
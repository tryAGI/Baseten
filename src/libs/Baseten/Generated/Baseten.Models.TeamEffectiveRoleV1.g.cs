
#nullable enable

namespace Baseten
{
    /// <summary>
    /// The team role that applies to a user, or `ADMIN` for an organization admin.<br/>
    /// Temporary; may be removed once fine-grained access control is available.
    /// </summary>
    public enum TeamEffectiveRoleV1
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        TeamAdmin,
        /// <summary>
        ///
        /// </summary>
        TeamMember,
        /// <summary>
        ///
        /// </summary>
        TeamViewer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TeamEffectiveRoleV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TeamEffectiveRoleV1 value)
        {
            return value switch
            {
                TeamEffectiveRoleV1.Admin => "ADMIN",
                TeamEffectiveRoleV1.TeamAdmin => "TEAM_ADMIN",
                TeamEffectiveRoleV1.TeamMember => "TEAM_MEMBER",
                TeamEffectiveRoleV1.TeamViewer => "TEAM_VIEWER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TeamEffectiveRoleV1? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => TeamEffectiveRoleV1.Admin,
                "TEAM_ADMIN" => TeamEffectiveRoleV1.TeamAdmin,
                "TEAM_MEMBER" => TeamEffectiveRoleV1.TeamMember,
                "TEAM_VIEWER" => TeamEffectiveRoleV1.TeamViewer,
                _ => null,
            };
        }
    }
}
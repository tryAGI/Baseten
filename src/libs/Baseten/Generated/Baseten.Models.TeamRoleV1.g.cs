
#nullable enable

namespace Baseten
{
    /// <summary>
    /// A team role a user can be given.<br/>
    /// Temporary; may be removed once fine-grained access control is available.
    /// </summary>
    public enum TeamRoleV1
    {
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
    public static class TeamRoleV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TeamRoleV1 value)
        {
            return value switch
            {
                TeamRoleV1.TeamAdmin => "TEAM_ADMIN",
                TeamRoleV1.TeamMember => "TEAM_MEMBER",
                TeamRoleV1.TeamViewer => "TEAM_VIEWER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TeamRoleV1? ToEnum(string value)
        {
            return value switch
            {
                "TEAM_ADMIN" => TeamRoleV1.TeamAdmin,
                "TEAM_MEMBER" => TeamRoleV1.TeamMember,
                "TEAM_VIEWER" => TeamRoleV1.TeamViewer,
                _ => null,
            };
        }
    }
}
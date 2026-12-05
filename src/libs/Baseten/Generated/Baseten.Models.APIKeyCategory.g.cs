
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Enum representing the category of an API key.
    /// </summary>
    public enum APIKeyCategory
    {
        /// <summary>
        ///
        /// </summary>
        Grid,
        /// <summary>
        ///
        /// </summary>
        Personal,
        /// <summary>
        ///
        /// </summary>
        ServiceAccount,
        /// <summary>
        ///
        /// </summary>
        WorkspaceExportMetrics,
        /// <summary>
        ///
        /// </summary>
        WorkspaceInvoke,
        /// <summary>
        ///
        /// </summary>
        WorkspaceManageAll,
        /// <summary>
        ///
        /// </summary>
        WorkspaceManageApiKeys,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class APIKeyCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this APIKeyCategory value)
        {
            return value switch
            {
                APIKeyCategory.Grid => "GRID",
                APIKeyCategory.Personal => "PERSONAL",
                APIKeyCategory.ServiceAccount => "SERVICE_ACCOUNT",
                APIKeyCategory.WorkspaceExportMetrics => "WORKSPACE_EXPORT_METRICS",
                APIKeyCategory.WorkspaceInvoke => "WORKSPACE_INVOKE",
                APIKeyCategory.WorkspaceManageAll => "WORKSPACE_MANAGE_ALL",
                APIKeyCategory.WorkspaceManageApiKeys => "WORKSPACE_MANAGE_API_KEYS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static APIKeyCategory? ToEnum(string value)
        {
            return value switch
            {
                "GRID" => APIKeyCategory.Grid,
                "PERSONAL" => APIKeyCategory.Personal,
                "SERVICE_ACCOUNT" => APIKeyCategory.ServiceAccount,
                "WORKSPACE_EXPORT_METRICS" => APIKeyCategory.WorkspaceExportMetrics,
                "WORKSPACE_INVOKE" => APIKeyCategory.WorkspaceInvoke,
                "WORKSPACE_MANAGE_ALL" => APIKeyCategory.WorkspaceManageAll,
                "WORKSPACE_MANAGE_API_KEYS" => APIKeyCategory.WorkspaceManageApiKeys,
                _ => null,
            };
        }
    }
}
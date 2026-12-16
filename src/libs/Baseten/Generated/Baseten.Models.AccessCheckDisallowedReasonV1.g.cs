
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Why an access check doesn't allow the permission: denied, or not answered.
    /// </summary>
    public enum AccessCheckDisallowedReasonV1
    {
        /// <summary>
        ///
        /// </summary>
        PermissionDenied,
        /// <summary>
        ///
        /// </summary>
        PermissionNotAvailable,
        /// <summary>
        ///
        /// </summary>
        PermissionNotFound,
        /// <summary>
        ///
        /// </summary>
        PermissionOutOfScope,
        /// <summary>
        ///
        /// </summary>
        ResourceNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AccessCheckDisallowedReasonV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AccessCheckDisallowedReasonV1 value)
        {
            return value switch
            {
                AccessCheckDisallowedReasonV1.PermissionDenied => "PERMISSION_DENIED",
                AccessCheckDisallowedReasonV1.PermissionNotAvailable => "PERMISSION_NOT_AVAILABLE",
                AccessCheckDisallowedReasonV1.PermissionNotFound => "PERMISSION_NOT_FOUND",
                AccessCheckDisallowedReasonV1.PermissionOutOfScope => "PERMISSION_OUT_OF_SCOPE",
                AccessCheckDisallowedReasonV1.ResourceNotFound => "RESOURCE_NOT_FOUND",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AccessCheckDisallowedReasonV1? ToEnum(string value)
        {
            return value switch
            {
                "PERMISSION_DENIED" => AccessCheckDisallowedReasonV1.PermissionDenied,
                "PERMISSION_NOT_AVAILABLE" => AccessCheckDisallowedReasonV1.PermissionNotAvailable,
                "PERMISSION_NOT_FOUND" => AccessCheckDisallowedReasonV1.PermissionNotFound,
                "PERMISSION_OUT_OF_SCOPE" => AccessCheckDisallowedReasonV1.PermissionOutOfScope,
                "RESOURCE_NOT_FOUND" => AccessCheckDisallowedReasonV1.ResourceNotFound,
                _ => null,
            };
        }
    }
}
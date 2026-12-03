
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Drive status, always uppercase.<br/>
    /// Example: DEPLOYED
    /// </summary>
    public enum DriveStatusV1
    {
        /// <summary>
        ///
        /// </summary>
        Deleting,
        /// <summary>
        ///
        /// </summary>
        Deployed,
        /// <summary>
        ///
        /// </summary>
        Deploying,
        /// <summary>
        ///
        /// </summary>
        Failed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DriveStatusV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DriveStatusV1 value)
        {
            return value switch
            {
                DriveStatusV1.Deleting => "DELETING",
                DriveStatusV1.Deployed => "DEPLOYED",
                DriveStatusV1.Deploying => "DEPLOYING",
                DriveStatusV1.Failed => "FAILED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DriveStatusV1? ToEnum(string value)
        {
            return value switch
            {
                "DELETING" => DriveStatusV1.Deleting,
                "DEPLOYED" => DriveStatusV1.Deployed,
                "DEPLOYING" => DriveStatusV1.Deploying,
                "FAILED" => DriveStatusV1.Failed,
                _ => null,
            };
        }
    }
}
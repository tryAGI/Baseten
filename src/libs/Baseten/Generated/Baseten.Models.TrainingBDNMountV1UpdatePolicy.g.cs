
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Default Value: pinned
    /// </summary>
    public enum TrainingBDNMountV1UpdatePolicy
    {
        /// <summary>
        ///
        /// </summary>
        Pinned,
        /// <summary>
        ///
        /// </summary>
        Watch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TrainingBDNMountV1UpdatePolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrainingBDNMountV1UpdatePolicy value)
        {
            return value switch
            {
                TrainingBDNMountV1UpdatePolicy.Pinned => "pinned",
                TrainingBDNMountV1UpdatePolicy.Watch => "watch",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrainingBDNMountV1UpdatePolicy? ToEnum(string value)
        {
            return value switch
            {
                "pinned" => TrainingBDNMountV1UpdatePolicy.Pinned,
                "watch" => TrainingBDNMountV1UpdatePolicy.Watch,
                _ => null,
            };
        }
    }
}
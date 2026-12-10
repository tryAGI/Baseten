
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Default Value: pinned
    /// </summary>
    public enum TrainingBDNMountResponseV1UpdatePolicy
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
    public static class TrainingBDNMountResponseV1UpdatePolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrainingBDNMountResponseV1UpdatePolicy value)
        {
            return value switch
            {
                TrainingBDNMountResponseV1UpdatePolicy.Pinned => "pinned",
                TrainingBDNMountResponseV1UpdatePolicy.Watch => "watch",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrainingBDNMountResponseV1UpdatePolicy? ToEnum(string value)
        {
            return value switch
            {
                "pinned" => TrainingBDNMountResponseV1UpdatePolicy.Pinned,
                "watch" => TrainingBDNMountResponseV1UpdatePolicy.Watch,
                _ => null,
            };
        }
    }
}
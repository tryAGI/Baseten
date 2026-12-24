
#nullable enable

namespace Baseten
{
    /// <summary>
    /// State of the snapshot. Only a READY snapshot can be forked.<br/>
    /// Example: READY
    /// </summary>
    public enum SandboxSnapshotStatusV1
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Ready,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxSnapshotStatusV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxSnapshotStatusV1 value)
        {
            return value switch
            {
                SandboxSnapshotStatusV1.Failed => "FAILED",
                SandboxSnapshotStatusV1.Pending => "PENDING",
                SandboxSnapshotStatusV1.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxSnapshotStatusV1? ToEnum(string value)
        {
            return value switch
            {
                "FAILED" => SandboxSnapshotStatusV1.Failed,
                "PENDING" => SandboxSnapshotStatusV1.Pending,
                "READY" => SandboxSnapshotStatusV1.Ready,
                _ => null,
            };
        }
    }
}
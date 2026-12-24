
#nullable enable

namespace Baseten
{
    /// <summary>
    /// Whether the sandbox accepted the command. It does not report whether the command itself succeeded.<br/>
    /// Example: SUCCEEDED
    /// </summary>
    public enum SandboxScheduleExecutionStatusV1
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Succeeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxScheduleExecutionStatusV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxScheduleExecutionStatusV1 value)
        {
            return value switch
            {
                SandboxScheduleExecutionStatusV1.Failed => "FAILED",
                SandboxScheduleExecutionStatusV1.Succeeded => "SUCCEEDED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxScheduleExecutionStatusV1? ToEnum(string value)
        {
            return value switch
            {
                "FAILED" => SandboxScheduleExecutionStatusV1.Failed,
                "SUCCEEDED" => SandboxScheduleExecutionStatusV1.Succeeded,
                _ => null,
            };
        }
    }
}
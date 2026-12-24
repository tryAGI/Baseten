
#nullable enable

namespace Baseten
{
    /// <summary>
    /// How the schedule fires. CRON repeats on a 5-field cron expression in UTC, AT runs once at an RFC 3339 time, SLEEP runs once after a duration from now and is stored as AT.<br/>
    /// Example: CRON
    /// </summary>
    public enum SandboxScheduleTypeV1
    {
        /// <summary>
        ///
        /// </summary>
        At,
        /// <summary>
        ///
        /// </summary>
        Cron,
        /// <summary>
        ///
        /// </summary>
        Sleep,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxScheduleTypeV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxScheduleTypeV1 value)
        {
            return value switch
            {
                SandboxScheduleTypeV1.At => "AT",
                SandboxScheduleTypeV1.Cron => "CRON",
                SandboxScheduleTypeV1.Sleep => "SLEEP",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxScheduleTypeV1? ToEnum(string value)
        {
            return value switch
            {
                "AT" => SandboxScheduleTypeV1.At,
                "CRON" => SandboxScheduleTypeV1.Cron,
                "SLEEP" => SandboxScheduleTypeV1.Sleep,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace Baseten
{
    /// <summary>
    /// Whether a Loops run or sampler runs on dedicated or serverless capacity.
    /// </summary>
    public enum AuditLogLoopsScopeV1
    {
        /// <summary>
        ///
        /// </summary>
        Dedicated,
        /// <summary>
        ///
        /// </summary>
        Serverless,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogLoopsScopeV1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogLoopsScopeV1 value)
        {
            return value switch
            {
                AuditLogLoopsScopeV1.Dedicated => "DEDICATED",
                AuditLogLoopsScopeV1.Serverless => "SERVERLESS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogLoopsScopeV1? ToEnum(string value)
        {
            return value switch
            {
                "DEDICATED" => AuditLogLoopsScopeV1.Dedicated,
                "SERVERLESS" => AuditLogLoopsScopeV1.Serverless,
                _ => null,
            };
        }
    }
}
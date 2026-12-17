
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum GridRouteFallbackRuleV1ConditionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        UpstreamError,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GridRouteFallbackRuleV1ConditionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GridRouteFallbackRuleV1ConditionDiscriminatorType value)
        {
            return value switch
            {
                GridRouteFallbackRuleV1ConditionDiscriminatorType.UpstreamError => "UPSTREAM_ERROR",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GridRouteFallbackRuleV1ConditionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "UPSTREAM_ERROR" => GridRouteFallbackRuleV1ConditionDiscriminatorType.UpstreamError,
                _ => null,
            };
        }
    }
}
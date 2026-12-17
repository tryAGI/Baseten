
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        UpstreamError,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpsertGridRouteFallbackRuleV1ConditionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType value)
        {
            return value switch
            {
                UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType.UpstreamError => "UPSTREAM_ERROR",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "UPSTREAM_ERROR" => UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType.UpstreamError,
                _ => null,
            };
        }
    }
}
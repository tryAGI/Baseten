
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum GridRouteFallbackRuleV1TargetDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        BasetenModelApi,
        /// <summary>
        ///
        /// </summary>
        Connection,
        /// <summary>
        ///
        /// </summary>
        Intelligent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GridRouteFallbackRuleV1TargetDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GridRouteFallbackRuleV1TargetDiscriminatorType value)
        {
            return value switch
            {
                GridRouteFallbackRuleV1TargetDiscriminatorType.BasetenModelApi => "BASETEN_MODEL_API",
                GridRouteFallbackRuleV1TargetDiscriminatorType.Connection => "CONNECTION",
                GridRouteFallbackRuleV1TargetDiscriminatorType.Intelligent => "INTELLIGENT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GridRouteFallbackRuleV1TargetDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "BASETEN_MODEL_API" => GridRouteFallbackRuleV1TargetDiscriminatorType.BasetenModelApi,
                "CONNECTION" => GridRouteFallbackRuleV1TargetDiscriminatorType.Connection,
                "INTELLIGENT" => GridRouteFallbackRuleV1TargetDiscriminatorType.Intelligent,
                _ => null,
            };
        }
    }
}
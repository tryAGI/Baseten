
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum UpsertGridRouteFallbackRuleV1TargetDiscriminatorType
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
    public static class UpsertGridRouteFallbackRuleV1TargetDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpsertGridRouteFallbackRuleV1TargetDiscriminatorType value)
        {
            return value switch
            {
                UpsertGridRouteFallbackRuleV1TargetDiscriminatorType.BasetenModelApi => "BASETEN_MODEL_API",
                UpsertGridRouteFallbackRuleV1TargetDiscriminatorType.Connection => "CONNECTION",
                UpsertGridRouteFallbackRuleV1TargetDiscriminatorType.Intelligent => "INTELLIGENT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpsertGridRouteFallbackRuleV1TargetDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "BASETEN_MODEL_API" => UpsertGridRouteFallbackRuleV1TargetDiscriminatorType.BasetenModelApi,
                "CONNECTION" => UpsertGridRouteFallbackRuleV1TargetDiscriminatorType.Connection,
                "INTELLIGENT" => UpsertGridRouteFallbackRuleV1TargetDiscriminatorType.Intelligent,
                _ => null,
            };
        }
    }
}
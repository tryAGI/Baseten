
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum GridConnectionConfigAnthropicV1AuthDiscriminatorMethod
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        Oidc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GridConnectionConfigAnthropicV1AuthDiscriminatorMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GridConnectionConfigAnthropicV1AuthDiscriminatorMethod value)
        {
            return value switch
            {
                GridConnectionConfigAnthropicV1AuthDiscriminatorMethod.ApiKey => "API_KEY",
                GridConnectionConfigAnthropicV1AuthDiscriminatorMethod.Oidc => "OIDC",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GridConnectionConfigAnthropicV1AuthDiscriminatorMethod? ToEnum(string value)
        {
            return value switch
            {
                "API_KEY" => GridConnectionConfigAnthropicV1AuthDiscriminatorMethod.ApiKey,
                "OIDC" => GridConnectionConfigAnthropicV1AuthDiscriminatorMethod.Oidc,
                _ => null,
            };
        }
    }
}
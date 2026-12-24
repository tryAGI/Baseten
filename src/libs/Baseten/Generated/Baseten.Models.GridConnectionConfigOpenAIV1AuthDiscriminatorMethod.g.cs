
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum GridConnectionConfigOpenAIV1AuthDiscriminatorMethod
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
    public static class GridConnectionConfigOpenAIV1AuthDiscriminatorMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GridConnectionConfigOpenAIV1AuthDiscriminatorMethod value)
        {
            return value switch
            {
                GridConnectionConfigOpenAIV1AuthDiscriminatorMethod.ApiKey => "API_KEY",
                GridConnectionConfigOpenAIV1AuthDiscriminatorMethod.Oidc => "OIDC",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? ToEnum(string value)
        {
            return value switch
            {
                "API_KEY" => GridConnectionConfigOpenAIV1AuthDiscriminatorMethod.ApiKey,
                "OIDC" => GridConnectionConfigOpenAIV1AuthDiscriminatorMethod.Oidc,
                _ => null,
            };
        }
    }
}
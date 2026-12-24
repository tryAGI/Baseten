
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod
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
    public static class UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod value)
        {
            return value switch
            {
                UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod.ApiKey => "API_KEY",
                UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod.Oidc => "OIDC",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod? ToEnum(string value)
        {
            return value switch
            {
                "API_KEY" => UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod.ApiKey,
                "OIDC" => UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod.Oidc,
                _ => null,
            };
        }
    }
}
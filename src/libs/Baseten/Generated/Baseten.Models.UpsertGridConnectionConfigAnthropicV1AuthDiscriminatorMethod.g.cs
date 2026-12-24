
#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public enum UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod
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
    public static class UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod value)
        {
            return value switch
            {
                UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod.ApiKey => "API_KEY",
                UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod.Oidc => "OIDC",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod? ToEnum(string value)
        {
            return value switch
            {
                "API_KEY" => UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod.ApiKey,
                "OIDC" => UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod.Oidc,
                _ => null,
            };
        }
    }
}
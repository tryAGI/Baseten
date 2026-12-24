#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    /// How the connection authenticates with Anthropic.
    /// </summary>
    public readonly partial struct Auth3 : global::System.IEquatable<Auth3>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod? Method { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.GridConnectionApiKeyAuthV1? ApiKey { get; init; }
#else
        public global::Baseten.GridConnectionApiKeyAuthV1? ApiKey { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiKey))]
#endif
        public bool IsApiKey => ApiKey != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiKey(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.GridConnectionApiKeyAuthV1? value)
        {
            value = ApiKey;
            return IsApiKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionApiKeyAuthV1 PickApiKey() => ApiKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKey' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.GridConnectionAnthropicOidcAuthV1? Oidc { get; init; }
#else
        public global::Baseten.GridConnectionAnthropicOidcAuthV1? Oidc { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oidc))]
#endif
        public bool IsOidc => Oidc != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOidc(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.GridConnectionAnthropicOidcAuthV1? value)
        {
            value = Oidc;
            return IsOidc;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionAnthropicOidcAuthV1 PickOidc() => Oidc is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oidc' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth3(global::Baseten.GridConnectionApiKeyAuthV1 value) => new Auth3((global::Baseten.GridConnectionApiKeyAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.GridConnectionApiKeyAuthV1?(Auth3 @this) => @this.ApiKey;

        /// <summary>
        ///
        /// </summary>
        public Auth3(global::Baseten.GridConnectionApiKeyAuthV1? value)
        {
            ApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth3 FromApiKey(global::Baseten.GridConnectionApiKeyAuthV1? value) => new Auth3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth3(global::Baseten.GridConnectionAnthropicOidcAuthV1 value) => new Auth3((global::Baseten.GridConnectionAnthropicOidcAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.GridConnectionAnthropicOidcAuthV1?(Auth3 @this) => @this.Oidc;

        /// <summary>
        ///
        /// </summary>
        public Auth3(global::Baseten.GridConnectionAnthropicOidcAuthV1? value)
        {
            Oidc = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth3 FromOidc(global::Baseten.GridConnectionAnthropicOidcAuthV1? value) => new Auth3(value);

        /// <summary>
        ///
        /// </summary>
        public Auth3(
            global::Baseten.GridConnectionConfigAnthropicV1AuthDiscriminatorMethod? method,
            global::Baseten.GridConnectionApiKeyAuthV1? apiKey,
            global::Baseten.GridConnectionAnthropicOidcAuthV1? oidc
            )
        {
            Method = method;

            ApiKey = apiKey;
            Oidc = oidc;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Oidc as object ??
            ApiKey as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ApiKey?.ToString() ??
            Oidc?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsApiKey && !IsOidc || !IsApiKey && IsOidc;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Baseten.GridConnectionApiKeyAuthV1, TResult>? apiKey = null,
            global::System.Func<global::Baseten.GridConnectionAnthropicOidcAuthV1, TResult>? oidc = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ApiKey is { } __value0 && apiKey != null)
            {
                return apiKey(__value0);
            }
            else if (Oidc is { } __value1 && oidc != null)
            {
                return oidc(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Baseten.GridConnectionApiKeyAuthV1>? apiKey = null,

            global::System.Action<global::Baseten.GridConnectionAnthropicOidcAuthV1>? oidc = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ApiKey is { } __value0)
            {
                apiKey?.Invoke(__value0);
            }
            else if (Oidc is { } __value1)
            {
                oidc?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Baseten.GridConnectionApiKeyAuthV1>? apiKey = null,
            global::System.Action<global::Baseten.GridConnectionAnthropicOidcAuthV1>? oidc = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ApiKey is { } __value0)
            {
                apiKey?.Invoke(__value0);
            }
            else if (Oidc is { } __value1)
            {
                oidc?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ApiKey,
                typeof(global::Baseten.GridConnectionApiKeyAuthV1),
                Oidc,
                typeof(global::Baseten.GridConnectionAnthropicOidcAuthV1),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(Auth3 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.GridConnectionApiKeyAuthV1?>.Default.Equals(ApiKey, other.ApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.GridConnectionAnthropicOidcAuthV1?>.Default.Equals(Oidc, other.Oidc)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Auth3 obj1, Auth3 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Auth3>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Auth3 obj1, Auth3 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Auth3 o && Equals(o);
        }
    }
}

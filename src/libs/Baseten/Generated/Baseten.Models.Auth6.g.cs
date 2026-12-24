#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    /// How the connection authenticates with Anthropic.
    /// </summary>
    public readonly partial struct Auth6 : global::System.IEquatable<Auth6>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod? Method { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.UpsertGridConnectionApiKeyAuthV1? ApiKey { get; init; }
#else
        public global::Baseten.UpsertGridConnectionApiKeyAuthV1? ApiKey { get; }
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
            out global::Baseten.UpsertGridConnectionApiKeyAuthV1? value)
        {
            value = ApiKey;
            return IsApiKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionApiKeyAuthV1 PickApiKey() => ApiKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiKey' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1? Oidc { get; init; }
#else
        public global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1? Oidc { get; }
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
            out global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1? value)
        {
            value = Oidc;
            return IsOidc;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1 PickOidc() => Oidc is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oidc' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth6(global::Baseten.UpsertGridConnectionApiKeyAuthV1 value) => new Auth6((global::Baseten.UpsertGridConnectionApiKeyAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.UpsertGridConnectionApiKeyAuthV1?(Auth6 @this) => @this.ApiKey;

        /// <summary>
        ///
        /// </summary>
        public Auth6(global::Baseten.UpsertGridConnectionApiKeyAuthV1? value)
        {
            ApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth6 FromApiKey(global::Baseten.UpsertGridConnectionApiKeyAuthV1? value) => new Auth6(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth6(global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1 value) => new Auth6((global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1?(Auth6 @this) => @this.Oidc;

        /// <summary>
        ///
        /// </summary>
        public Auth6(global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1? value)
        {
            Oidc = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth6 FromOidc(global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1? value) => new Auth6(value);

        /// <summary>
        ///
        /// </summary>
        public Auth6(
            global::Baseten.UpsertGridConnectionConfigAnthropicV1AuthDiscriminatorMethod? method,
            global::Baseten.UpsertGridConnectionApiKeyAuthV1? apiKey,
            global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1? oidc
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
            global::System.Func<global::Baseten.UpsertGridConnectionApiKeyAuthV1, TResult>? apiKey = null,
            global::System.Func<global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1, TResult>? oidc = null,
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
            global::System.Action<global::Baseten.UpsertGridConnectionApiKeyAuthV1>? apiKey = null,

            global::System.Action<global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1>? oidc = null,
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
            global::System.Action<global::Baseten.UpsertGridConnectionApiKeyAuthV1>? apiKey = null,
            global::System.Action<global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1>? oidc = null,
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
                typeof(global::Baseten.UpsertGridConnectionApiKeyAuthV1),
                Oidc,
                typeof(global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1),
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
        public bool Equals(Auth6 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.UpsertGridConnectionApiKeyAuthV1?>.Default.Equals(ApiKey, other.ApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.UpsertGridConnectionAnthropicOidcAuthV1?>.Default.Equals(Oidc, other.Oidc)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Auth6 obj1, Auth6 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Auth6>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Auth6 obj1, Auth6 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Auth6 o && Equals(o);
        }
    }
}

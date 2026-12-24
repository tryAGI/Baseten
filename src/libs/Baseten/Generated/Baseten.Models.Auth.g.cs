#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    /// How the connection authenticates with OpenAI.
    /// </summary>
    public readonly partial struct Auth : global::System.IEquatable<Auth>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? Method { get; }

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
        public global::Baseten.GridConnectionOpenAIOidcAuthV1? Oidc { get; init; }
#else
        public global::Baseten.GridConnectionOpenAIOidcAuthV1? Oidc { get; }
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
            out global::Baseten.GridConnectionOpenAIOidcAuthV1? value)
        {
            value = Oidc;
            return IsOidc;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridConnectionOpenAIOidcAuthV1 PickOidc() => Oidc is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oidc' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth(global::Baseten.GridConnectionApiKeyAuthV1 value) => new Auth((global::Baseten.GridConnectionApiKeyAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.GridConnectionApiKeyAuthV1?(Auth @this) => @this.ApiKey;

        /// <summary>
        ///
        /// </summary>
        public Auth(global::Baseten.GridConnectionApiKeyAuthV1? value)
        {
            ApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth FromApiKey(global::Baseten.GridConnectionApiKeyAuthV1? value) => new Auth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth(global::Baseten.GridConnectionOpenAIOidcAuthV1 value) => new Auth((global::Baseten.GridConnectionOpenAIOidcAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.GridConnectionOpenAIOidcAuthV1?(Auth @this) => @this.Oidc;

        /// <summary>
        ///
        /// </summary>
        public Auth(global::Baseten.GridConnectionOpenAIOidcAuthV1? value)
        {
            Oidc = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth FromOidc(global::Baseten.GridConnectionOpenAIOidcAuthV1? value) => new Auth(value);

        /// <summary>
        ///
        /// </summary>
        public Auth(
            global::Baseten.GridConnectionConfigOpenAIV1AuthDiscriminatorMethod? method,
            global::Baseten.GridConnectionApiKeyAuthV1? apiKey,
            global::Baseten.GridConnectionOpenAIOidcAuthV1? oidc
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
            global::System.Func<global::Baseten.GridConnectionOpenAIOidcAuthV1, TResult>? oidc = null,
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

            global::System.Action<global::Baseten.GridConnectionOpenAIOidcAuthV1>? oidc = null,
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
            global::System.Action<global::Baseten.GridConnectionOpenAIOidcAuthV1>? oidc = null,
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
                typeof(global::Baseten.GridConnectionOpenAIOidcAuthV1),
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
        public bool Equals(Auth other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.GridConnectionApiKeyAuthV1?>.Default.Equals(ApiKey, other.ApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.GridConnectionOpenAIOidcAuthV1?>.Default.Equals(Oidc, other.Oidc)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Auth obj1, Auth obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Auth>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Auth obj1, Auth obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Auth o && Equals(o);
        }
    }
}

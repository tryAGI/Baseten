#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    /// How the connection authenticates with OpenAI.
    /// </summary>
    public readonly partial struct Auth4 : global::System.IEquatable<Auth4>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod? Method { get; }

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
        public global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1? Oidc { get; init; }
#else
        public global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1? Oidc { get; }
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
            out global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1? value)
        {
            value = Oidc;
            return IsOidc;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1 PickOidc() => Oidc is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oidc' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth4(global::Baseten.UpsertGridConnectionApiKeyAuthV1 value) => new Auth4((global::Baseten.UpsertGridConnectionApiKeyAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.UpsertGridConnectionApiKeyAuthV1?(Auth4 @this) => @this.ApiKey;

        /// <summary>
        ///
        /// </summary>
        public Auth4(global::Baseten.UpsertGridConnectionApiKeyAuthV1? value)
        {
            ApiKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth4 FromApiKey(global::Baseten.UpsertGridConnectionApiKeyAuthV1? value) => new Auth4(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Auth4(global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1 value) => new Auth4((global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1?(Auth4 @this) => @this.Oidc;

        /// <summary>
        ///
        /// </summary>
        public Auth4(global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1? value)
        {
            Oidc = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Auth4 FromOidc(global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1? value) => new Auth4(value);

        /// <summary>
        ///
        /// </summary>
        public Auth4(
            global::Baseten.UpsertGridConnectionConfigOpenAIV1AuthDiscriminatorMethod? method,
            global::Baseten.UpsertGridConnectionApiKeyAuthV1? apiKey,
            global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1? oidc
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
            global::System.Func<global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1, TResult>? oidc = null,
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

            global::System.Action<global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1>? oidc = null,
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
            global::System.Action<global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1>? oidc = null,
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
                typeof(global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1),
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
        public bool Equals(Auth4 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.UpsertGridConnectionApiKeyAuthV1?>.Default.Equals(ApiKey, other.ApiKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Baseten.UpsertGridConnectionOpenAIOidcAuthV1?>.Default.Equals(Oidc, other.Oidc)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Auth4 obj1, Auth4 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Auth4>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Auth4 obj1, Auth4 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Auth4 o && Equals(o);
        }
    }
}

#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ConditionsItem2 : global::System.IEquatable<ConditionsItem2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? UpstreamError { get; init; }
#else
        public global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? UpstreamError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpstreamError))]
#endif
        public bool IsUpstreamError => UpstreamError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpstreamError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? value)
        {
            value = UpstreamError;
            return IsUpstreamError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1 PickUpstreamError() => UpstreamError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpstreamError' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ConditionsItem2(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1 value) => new ConditionsItem2((global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1?(ConditionsItem2 @this) => @this.UpstreamError;

        /// <summary>
        ///
        /// </summary>
        public ConditionsItem2(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? value)
        {
            UpstreamError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ConditionsItem2 FromUpstreamError(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? value) => new ConditionsItem2(value);

        /// <summary>
        ///
        /// </summary>
        public ConditionsItem2(
            global::Baseten.UpsertGridRouteFallbackRuleV1ConditionDiscriminatorType? type,
            global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1? upstreamError
            )
        {
            Type = type;

            UpstreamError = upstreamError;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UpstreamError as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UpstreamError?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUpstreamError;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1, TResult>? upstreamError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UpstreamError is { } __value0 && upstreamError != null)
            {
                return upstreamError(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1>? upstreamError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UpstreamError is { } __value0)
            {
                upstreamError?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1>? upstreamError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UpstreamError is { } __value0)
            {
                upstreamError?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                UpstreamError,
                typeof(global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1),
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
        public bool Equals(ConditionsItem2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.UpsertGridRouteUpstreamErrorFallbackConditionV1?>.Default.Equals(UpstreamError, other.UpstreamError)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ConditionsItem2 obj1, ConditionsItem2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ConditionsItem2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ConditionsItem2 obj1, ConditionsItem2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ConditionsItem2 o && Equals(o);
        }
    }
}

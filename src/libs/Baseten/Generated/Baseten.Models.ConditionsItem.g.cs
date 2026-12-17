#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Baseten
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ConditionsItem : global::System.IEquatable<ConditionsItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? UpstreamError { get; init; }
#else
        public global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? UpstreamError { get; }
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
            out global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? value)
        {
            value = UpstreamError;
            return IsUpstreamError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Baseten.GridRouteUpstreamErrorFallbackConditionV1 PickUpstreamError() => UpstreamError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpstreamError' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ConditionsItem(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1 value) => new ConditionsItem((global::Baseten.GridRouteUpstreamErrorFallbackConditionV1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Baseten.GridRouteUpstreamErrorFallbackConditionV1?(ConditionsItem @this) => @this.UpstreamError;

        /// <summary>
        ///
        /// </summary>
        public ConditionsItem(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? value)
        {
            UpstreamError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ConditionsItem FromUpstreamError(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? value) => new ConditionsItem(value);

        /// <summary>
        ///
        /// </summary>
        public ConditionsItem(
            global::Baseten.GridRouteFallbackRuleV1ConditionDiscriminatorType? type,
            global::Baseten.GridRouteUpstreamErrorFallbackConditionV1? upstreamError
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
            global::System.Func<global::Baseten.GridRouteUpstreamErrorFallbackConditionV1, TResult>? upstreamError = null,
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
            global::System.Action<global::Baseten.GridRouteUpstreamErrorFallbackConditionV1>? upstreamError = null,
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
            global::System.Action<global::Baseten.GridRouteUpstreamErrorFallbackConditionV1>? upstreamError = null,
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
                typeof(global::Baseten.GridRouteUpstreamErrorFallbackConditionV1),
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
        public bool Equals(ConditionsItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Baseten.GridRouteUpstreamErrorFallbackConditionV1?>.Default.Equals(UpstreamError, other.UpstreamError)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ConditionsItem obj1, ConditionsItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ConditionsItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ConditionsItem obj1, ConditionsItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ConditionsItem o && Equals(o);
        }
    }
}

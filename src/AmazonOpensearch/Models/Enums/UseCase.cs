using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The primary use case for the domain. For valid values, see DomainUseCase.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UseCase>))]
public sealed class UseCase : OpenStringEnum<UseCase>
{
    private UseCase(string value) : base(value)
    {
    }

    public static readonly UseCase Search = new("SEARCH");

    public static readonly UseCase Vector = new("VECTOR");

    public static readonly UseCase Observability = new("OBSERVABILITY");

    public static readonly UseCase Mixed = new("MIXED");

    public TResult Match<TResult>(Func<TResult> onSearch,
        Func<TResult> onVector,
        Func<TResult> onObservability,
        Func<TResult> onMixed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Search => onSearch(),
            _ when this == Vector => onVector(),
            _ when this == Observability => onObservability(),
            _ when this == Mixed => onMixed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSearch,
        Action onVector,
        Action onObservability,
        Action onMixed,
        Action<string> otherwise)
    {
        if (this == Search) onSearch();
        else if (this == Vector) onVector();
        else if (this == Observability) onObservability();
        else if (this == Mixed) onMixed();
        else otherwise(Value);
    }
}

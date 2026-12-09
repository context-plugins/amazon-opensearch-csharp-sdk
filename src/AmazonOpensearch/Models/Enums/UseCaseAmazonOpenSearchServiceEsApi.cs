using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The primary use case for the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UseCaseAmazonOpenSearchServiceEsApi>))]
public sealed class UseCaseAmazonOpenSearchServiceEsApi : OpenStringEnum<UseCaseAmazonOpenSearchServiceEsApi>
{
    private UseCaseAmazonOpenSearchServiceEsApi(string value) : base(value)
    {
    }

    public static readonly UseCaseAmazonOpenSearchServiceEsApi Search = new("SEARCH");

    public static readonly UseCaseAmazonOpenSearchServiceEsApi Vector = new("VECTOR");

    public static readonly UseCaseAmazonOpenSearchServiceEsApi Observability = new("OBSERVABILITY");

    public static readonly UseCaseAmazonOpenSearchServiceEsApi Mixed = new("MIXED");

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

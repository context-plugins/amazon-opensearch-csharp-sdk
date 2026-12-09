using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The primary use case for the domain. For valid values, see DomainUseCase.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UseCaseOpensearchDomain202111Request>))]
public sealed class UseCaseOpensearchDomain202111Request : OpenStringEnum<UseCaseOpensearchDomain202111Request>
{
    private UseCaseOpensearchDomain202111Request(string value) : base(value)
    {
    }

    public static readonly UseCaseOpensearchDomain202111Request Search = new("SEARCH");

    public static readonly UseCaseOpensearchDomain202111Request Vector = new("VECTOR");

    public static readonly UseCaseOpensearchDomain202111Request Observability = new("OBSERVABILITY");

    public static readonly UseCaseOpensearchDomain202111Request Mixed = new("MIXED");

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

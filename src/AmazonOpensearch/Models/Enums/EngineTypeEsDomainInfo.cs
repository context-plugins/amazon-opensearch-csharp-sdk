using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the EngineType of the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngineTypeEsDomainInfo>))]
public sealed class EngineTypeEsDomainInfo : OpenStringEnum<EngineTypeEsDomainInfo>
{
    private EngineTypeEsDomainInfo(string value) : base(value)
    {
    }

    public static readonly EngineTypeEsDomainInfo OpenSearch = new("OpenSearch");

    public static readonly EngineTypeEsDomainInfo Elasticsearch = new("Elasticsearch");

    public TResult Match<TResult>(Func<TResult> onOpenSearch,
        Func<TResult> onElasticsearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearch => onOpenSearch(),
            _ when this == Elasticsearch => onElasticsearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearch, Action onElasticsearch, Action<string> otherwise)
    {
        if (this == OpenSearch) onOpenSearch();
        else if (this == Elasticsearch) onElasticsearch();
        else otherwise(Value);
    }
}

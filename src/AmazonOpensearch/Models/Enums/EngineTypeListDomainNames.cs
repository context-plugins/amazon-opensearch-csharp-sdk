using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EngineTypeListDomainNames>))]
public sealed class EngineTypeListDomainNames : OpenStringEnum<EngineTypeListDomainNames>
{
    private EngineTypeListDomainNames(string value) : base(value)
    {
    }

    public static readonly EngineTypeListDomainNames OpenSearch = new("OpenSearch");

    public static readonly EngineTypeListDomainNames Elasticsearch = new("Elasticsearch");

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

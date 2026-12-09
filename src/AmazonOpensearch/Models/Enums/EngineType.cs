using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of search engine that the domain is running.OpenSearch for an OpenSearch engine, or Elasticsearch for a legacy Elasticsearch OSS engine.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngineType>))]
public sealed class EngineType : OpenStringEnum<EngineType>
{
    private EngineType(string value) : base(value)
    {
    }

    public static readonly EngineType OpenSearch = new("OpenSearch");

    public static readonly EngineType Elasticsearch = new("Elasticsearch");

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

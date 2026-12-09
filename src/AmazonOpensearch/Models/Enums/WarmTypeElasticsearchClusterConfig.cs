using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The instance type for the Elasticsearch cluster's warm nodes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WarmTypeElasticsearchClusterConfig>))]
public sealed class WarmTypeElasticsearchClusterConfig : OpenStringEnum<WarmTypeElasticsearchClusterConfig>
{
    private WarmTypeElasticsearchClusterConfig(string value) : base(value)
    {
    }

    public static readonly WarmTypeElasticsearchClusterConfig Ultrawarm1MediumElasticsearch = new(
        "ultrawarm1.medium.elasticsearch");

    public static readonly WarmTypeElasticsearchClusterConfig Ultrawarm1LargeElasticsearch = new(
        "ultrawarm1.large.elasticsearch");

    public TResult Match<TResult>(Func<TResult> onUltrawarm1MediumElasticsearch,
        Func<TResult> onUltrawarm1LargeElasticsearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ultrawarm1MediumElasticsearch => onUltrawarm1MediumElasticsearch(),
            _ when this == Ultrawarm1LargeElasticsearch => onUltrawarm1LargeElasticsearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onUltrawarm1MediumElasticsearch,
        Action onUltrawarm1LargeElasticsearch,
        Action<string> otherwise)
    {
        if (this == Ultrawarm1MediumElasticsearch) onUltrawarm1MediumElasticsearch();
        else if (this == Ultrawarm1LargeElasticsearch) onUltrawarm1LargeElasticsearch();
        else otherwise(Value);
    }
}

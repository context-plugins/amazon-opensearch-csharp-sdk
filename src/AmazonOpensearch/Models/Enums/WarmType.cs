using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The instance type for the cluster's warm nodes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WarmType>))]
public sealed class WarmType : OpenStringEnum<WarmType>
{
    private WarmType(string value) : base(value)
    {
    }

    public static readonly WarmType Ultrawarm1MediumSearch = new("ultrawarm1.medium.search");

    public static readonly WarmType Ultrawarm1LargeSearch = new("ultrawarm1.large.search");

    public static readonly WarmType Ultrawarm1XlargeSearch = new("ultrawarm1.xlarge.search");

    public TResult Match<TResult>(Func<TResult> onUltrawarm1MediumSearch,
        Func<TResult> onUltrawarm1LargeSearch,
        Func<TResult> onUltrawarm1XlargeSearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ultrawarm1MediumSearch => onUltrawarm1MediumSearch(),
            _ when this == Ultrawarm1LargeSearch => onUltrawarm1LargeSearch(),
            _ when this == Ultrawarm1XlargeSearch => onUltrawarm1XlargeSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onUltrawarm1MediumSearch,
        Action onUltrawarm1LargeSearch,
        Action onUltrawarm1XlargeSearch,
        Action<string> otherwise)
    {
        if (this == Ultrawarm1MediumSearch) onUltrawarm1MediumSearch();
        else if (this == Ultrawarm1LargeSearch) onUltrawarm1LargeSearch();
        else if (this == Ultrawarm1XlargeSearch) onUltrawarm1XlargeSearch();
        else otherwise(Value);
    }
}

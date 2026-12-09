using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The engine mode for the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngineModeAmazonOpenSearchServiceEsApi>))]
public sealed class EngineModeAmazonOpenSearchServiceEsApi : OpenStringEnum<EngineModeAmazonOpenSearchServiceEsApi>
{
    private EngineModeAmazonOpenSearchServiceEsApi(string value) : base(value)
    {
    }

    public static readonly EngineModeAmazonOpenSearchServiceEsApi General = new("GENERAL");

    public static readonly EngineModeAmazonOpenSearchServiceEsApi Optimized = new("OPTIMIZED");

    public TResult Match<TResult>(Func<TResult> onGeneral,
        Func<TResult> onOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == General => onGeneral(),
            _ when this == Optimized => onOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneral, Action onOptimized, Action<string> otherwise)
    {
        if (this == General) onGeneral();
        else if (this == Optimized) onOptimized();
        else otherwise(Value);
    }
}

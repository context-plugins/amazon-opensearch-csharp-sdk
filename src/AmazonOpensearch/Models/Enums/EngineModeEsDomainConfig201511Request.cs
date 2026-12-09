using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The engine mode for the domain. For valid values and requirements, see DomainEngineMode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngineModeEsDomainConfig201511Request>))]
public sealed class EngineModeEsDomainConfig201511Request : OpenStringEnum<EngineModeEsDomainConfig201511Request>
{
    private EngineModeEsDomainConfig201511Request(string value) : base(value)
    {
    }

    public static readonly EngineModeEsDomainConfig201511Request General = new("GENERAL");

    public static readonly EngineModeEsDomainConfig201511Request Optimized = new("OPTIMIZED");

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

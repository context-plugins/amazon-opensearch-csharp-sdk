using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The engine mode for the domain. For valid values and requirements, see EngineMode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EngineModeOpensearchDomain202111Request>))]
public sealed class EngineModeOpensearchDomain202111Request : OpenStringEnum<EngineModeOpensearchDomain202111Request>
{
    private EngineModeOpensearchDomain202111Request(string value) : base(value)
    {
    }

    public static readonly EngineModeOpensearchDomain202111Request General = new("GENERAL");

    public static readonly EngineModeOpensearchDomain202111Request Optimized = new("OPTIMIZED");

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

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The engine mode configured for the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptionsEngineModeStatus>))]
public sealed class OptionsEngineModeStatus : OpenStringEnum<OptionsEngineModeStatus>
{
    private OptionsEngineModeStatus(string value) : base(value)
    {
    }

    public static readonly OptionsEngineModeStatus General = new("GENERAL");

    public static readonly OptionsEngineModeStatus Optimized = new("OPTIMIZED");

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

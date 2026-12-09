using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The thumbs up or thumbs down feedback for the insight. Possible values are Up and Down.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Thumbs>))]
public sealed class Thumbs : OpenStringEnum<Thumbs>
{
    private Thumbs(string value) : base(value)
    {
    }

    public static readonly Thumbs Up = new("Up");

    public static readonly Thumbs Down = new("Down");

    public TResult Match<TResult>(Func<TResult> onUp, Func<TResult> onDown, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Up => onUp(),
            _ when this == Down => onDown(),
            _ => otherwise(Value)
        };

    public void Match(Action onUp, Action onDown, Action<string> otherwise)
    {
        if (this == Up) onUp();
        else if (this == Down) onDown();
        else otherwise(Value);
    }
}

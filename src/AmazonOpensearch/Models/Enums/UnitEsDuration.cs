using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the unit of a maintenance schedule duration. Valid value is HOURS. See the Developer Guide for more information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitEsDuration>))]
public sealed class UnitEsDuration : OpenStringEnum<UnitEsDuration>
{
    private UnitEsDuration(string value) : base(value)
    {
    }

    public static readonly UnitEsDuration Hours = new("HOURS");

    public TResult Match<TResult>(Func<TResult> onHours, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hours => onHours(),
            _ => otherwise(Value)
        };

    public void Match(Action onHours, Action<string> otherwise)
    {
        if (this == Hours) onHours();
        else otherwise(Value);
    }
}

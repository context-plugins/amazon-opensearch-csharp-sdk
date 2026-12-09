using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The unit of measurement for the duration of a maintenance schedule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Hours = new("HOURS");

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

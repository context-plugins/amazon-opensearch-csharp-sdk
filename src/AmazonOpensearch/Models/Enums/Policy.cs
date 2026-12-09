using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// How the comparison treats this field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Policy>))]
public sealed class Policy : OpenStringEnum<Policy>
{
    private Policy(string value) : base(value)
    {
    }

    public static readonly Policy Redacted = new("redacted");

    public TResult Match<TResult>(Func<TResult> onRedacted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Redacted => onRedacted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRedacted, Action<string> otherwise)
    {
        if (this == Redacted) onRedacted();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The severity of the validation failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeverityValidationFailure>))]
public sealed class SeverityValidationFailure : OpenStringEnum<SeverityValidationFailure>
{
    private SeverityValidationFailure(string value) : base(value)
    {
    }

    public static readonly SeverityValidationFailure Critical = new("Critical");

    public static readonly SeverityValidationFailure Warning = new("Warning");

    public TResult Match<TResult>(Func<TResult> onCritical, Func<TResult> onWarning, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Critical => onCritical(),
            _ when this == Warning => onWarning(),
            _ => otherwise(Value)
        };

    public void Match(Action onCritical, Action onWarning, Action<string> otherwise)
    {
        if (this == Critical) onCritical();
        else if (this == Warning) onWarning();
        else otherwise(Value);
    }
}

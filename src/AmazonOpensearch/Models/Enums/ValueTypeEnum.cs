using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of value that is currently being modified. Properties can have two types: PLAIN_TEXT: Contain direct values such as "1", "True", or "c5.large.search". STRINGIFIED_JSON: Contain content in JSON format, such as {"Enabled":"True"}".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueTypeEnum>))]
public sealed class ValueTypeEnum : OpenStringEnum<ValueTypeEnum>
{
    private ValueTypeEnum(string value) : base(value)
    {
    }

    public static readonly ValueTypeEnum PlainText = new("PLAIN_TEXT");

    public static readonly ValueTypeEnum StringifiedJson = new("STRINGIFIED_JSON");

    public TResult Match<TResult>(Func<TResult> onPlainText,
        Func<TResult> onStringifiedJson,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PlainText => onPlainText(),
            _ when this == StringifiedJson => onStringifiedJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlainText, Action onStringifiedJson, Action<string> otherwise)
    {
        if (this == PlainText) onPlainText();
        else if (this == StringifiedJson) onStringifiedJson();
        else otherwise(Value);
    }
}

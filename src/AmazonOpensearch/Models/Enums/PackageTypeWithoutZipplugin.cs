using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Currently supports only TXT-DICTIONARY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PackageTypeWithoutZipplugin>))]
public sealed class PackageTypeWithoutZipplugin : OpenStringEnum<PackageTypeWithoutZipplugin>
{
    private PackageTypeWithoutZipplugin(string value) : base(value)
    {
    }

    public static readonly PackageTypeWithoutZipplugin TxtDictionary = new("TXT-DICTIONARY");

    public TResult Match<TResult>(Func<TResult> onTxtDictionary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TxtDictionary => onTxtDictionary(),
            _ => otherwise(Value)
        };

    public void Match(Action onTxtDictionary, Action<string> otherwise)
    {
        if (this == TxtDictionary) onTxtDictionary();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Currently supports only TXT-DICTIONARY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PackageTypeEsDomainPackageDetails>))]
public sealed class PackageTypeEsDomainPackageDetails : OpenStringEnum<PackageTypeEsDomainPackageDetails>
{
    private PackageTypeEsDomainPackageDetails(string value) : base(value)
    {
    }

    public static readonly PackageTypeEsDomainPackageDetails TxtDictionary = new("TXT-DICTIONARY");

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

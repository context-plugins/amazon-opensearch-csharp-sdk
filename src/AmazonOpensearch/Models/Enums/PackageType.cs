using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of package.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PackageType>))]
public sealed class PackageType : OpenStringEnum<PackageType>
{
    private PackageType(string value) : base(value)
    {
    }

    public static readonly PackageType TxtDictionary = new("TXT-DICTIONARY");

    public static readonly PackageType ZipPlugin = new("ZIP-PLUGIN");

    public static readonly PackageType PackageLicense = new("PACKAGE-LICENSE");

    public static readonly PackageType PackageConfig = new("PACKAGE-CONFIG");

    public TResult Match<TResult>(Func<TResult> onTxtDictionary,
        Func<TResult> onZipPlugin,
        Func<TResult> onPackageLicense,
        Func<TResult> onPackageConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TxtDictionary => onTxtDictionary(),
            _ when this == ZipPlugin => onZipPlugin(),
            _ when this == PackageLicense => onPackageLicense(),
            _ when this == PackageConfig => onPackageConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onTxtDictionary,
        Action onZipPlugin,
        Action onPackageLicense,
        Action onPackageConfig,
        Action<string> otherwise)
    {
        if (this == TxtDictionary) onTxtDictionary();
        else if (this == ZipPlugin) onZipPlugin();
        else if (this == PackageLicense) onPackageLicense();
        else if (this == PackageConfig) onPackageConfig();
        else otherwise(Value);
    }
}

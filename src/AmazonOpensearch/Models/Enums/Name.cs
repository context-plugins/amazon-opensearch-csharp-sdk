using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Any field from PackageDetails.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name PackageId = new("PackageID");

    public static readonly Name PackageName = new("PackageName");

    public static readonly Name PackageStatus = new("PackageStatus");

    public static readonly Name PackageType = new("PackageType");

    public static readonly Name EngineVersion = new("EngineVersion");

    public static readonly Name PackageOwner = new("PackageOwner");

    public TResult Match<TResult>(Func<TResult> onPackageId,
        Func<TResult> onPackageName,
        Func<TResult> onPackageStatus,
        Func<TResult> onPackageType,
        Func<TResult> onEngineVersion,
        Func<TResult> onPackageOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PackageId => onPackageId(),
            _ when this == PackageName => onPackageName(),
            _ when this == PackageStatus => onPackageStatus(),
            _ when this == PackageType => onPackageType(),
            _ when this == EngineVersion => onEngineVersion(),
            _ when this == PackageOwner => onPackageOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onPackageId,
        Action onPackageName,
        Action onPackageStatus,
        Action onPackageType,
        Action onEngineVersion,
        Action onPackageOwner,
        Action<string> otherwise)
    {
        if (this == PackageId) onPackageId();
        else if (this == PackageName) onPackageName();
        else if (this == PackageStatus) onPackageStatus();
        else if (this == PackageType) onPackageType();
        else if (this == EngineVersion) onEngineVersion();
        else if (this == PackageOwner) onPackageOwner();
        else otherwise(Value);
    }
}

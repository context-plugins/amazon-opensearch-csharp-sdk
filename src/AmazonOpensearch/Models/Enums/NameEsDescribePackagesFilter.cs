using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Any field from PackageDetails.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEsDescribePackagesFilter>))]
public sealed class NameEsDescribePackagesFilter : OpenStringEnum<NameEsDescribePackagesFilter>
{
    private NameEsDescribePackagesFilter(string value) : base(value)
    {
    }

    public static readonly NameEsDescribePackagesFilter PackageId = new("PackageID");

    public static readonly NameEsDescribePackagesFilter PackageName = new("PackageName");

    public static readonly NameEsDescribePackagesFilter PackageStatus = new("PackageStatus");

    public TResult Match<TResult>(Func<TResult> onPackageId,
        Func<TResult> onPackageName,
        Func<TResult> onPackageStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PackageId => onPackageId(),
            _ when this == PackageName => onPackageName(),
            _ when this == PackageStatus => onPackageStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onPackageId, Action onPackageName, Action onPackageStatus, Action<string> otherwise)
    {
        if (this == PackageId) onPackageId();
        else if (this == PackageName) onPackageName();
        else if (this == PackageStatus) onPackageStatus();
        else otherwise(Value);
    }
}

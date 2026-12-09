using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Current state of the package. Values are COPYING/COPY_FAILED/AVAILABLE/DELETING/DELETE_FAILED
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PackageStatusEsPackageDetails>))]
public sealed class PackageStatusEsPackageDetails : OpenStringEnum<PackageStatusEsPackageDetails>
{
    private PackageStatusEsPackageDetails(string value) : base(value)
    {
    }

    public static readonly PackageStatusEsPackageDetails Copying = new("COPYING");

    public static readonly PackageStatusEsPackageDetails CopyFailed = new("COPY_FAILED");

    public static readonly PackageStatusEsPackageDetails Validating = new("VALIDATING");

    public static readonly PackageStatusEsPackageDetails ValidationFailed = new("VALIDATION_FAILED");

    public static readonly PackageStatusEsPackageDetails Available = new("AVAILABLE");

    public static readonly PackageStatusEsPackageDetails Deleting = new("DELETING");

    public static readonly PackageStatusEsPackageDetails Deleted = new("DELETED");

    public static readonly PackageStatusEsPackageDetails DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCopying,
        Func<TResult> onCopyFailed,
        Func<TResult> onValidating,
        Func<TResult> onValidationFailed,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Copying => onCopying(),
            _ when this == CopyFailed => onCopyFailed(),
            _ when this == Validating => onValidating(),
            _ when this == ValidationFailed => onValidationFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCopying,
        Action onCopyFailed,
        Action onValidating,
        Action onValidationFailed,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Copying) onCopying();
        else if (this == CopyFailed) onCopyFailed();
        else if (this == Validating) onValidating();
        else if (this == ValidationFailed) onValidationFailed();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}

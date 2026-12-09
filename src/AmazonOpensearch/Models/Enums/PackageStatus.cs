using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the package. The available options are AVAILABLE, COPYING, COPY_FAILED, VALIDATNG, VALIDATION_FAILED, DELETING, and DELETE_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PackageStatus>))]
public sealed class PackageStatus : OpenStringEnum<PackageStatus>
{
    private PackageStatus(string value) : base(value)
    {
    }

    public static readonly PackageStatus Copying = new("COPYING");

    public static readonly PackageStatus CopyFailed = new("COPY_FAILED");

    public static readonly PackageStatus Validating = new("VALIDATING");

    public static readonly PackageStatus ValidationFailed = new("VALIDATION_FAILED");

    public static readonly PackageStatus Available = new("AVAILABLE");

    public static readonly PackageStatus Deleting = new("DELETING");

    public static readonly PackageStatus Deleted = new("DELETED");

    public static readonly PackageStatus DeleteFailed = new("DELETE_FAILED");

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

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The reason for the capability failure. Possible values: KMS_KEY_INSUFFICIENT_PERMISSION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason KmsKeyInsufficientPermission = new("KMS_KEY_INSUFFICIENT_PERMISSION");

    public TResult Match<TResult>(Func<TResult> onKmsKeyInsufficientPermission, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KmsKeyInsufficientPermission => onKmsKeyInsufficientPermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onKmsKeyInsufficientPermission, Action<string> otherwise)
    {
        if (this == KmsKeyInsufficientPermission) onKmsKeyInsufficientPermission();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of encryption at rest applied to the domain's data. Valid values are DISK and NATIVE. DISK is the default and uses volume-level encryption. NATIVE uses engine-native, index-level encryption and requires encryption at rest to be enabled and OpenSearch version 3.3 or later. After the mode is set to NATIVE, it can't be changed back to DISK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionMode>))]
public sealed class EncryptionMode : OpenStringEnum<EncryptionMode>
{
    private EncryptionMode(string value) : base(value)
    {
    }

    public static readonly EncryptionMode Disk = new("DISK");

    public static readonly EncryptionMode Native = new("NATIVE");

    public TResult Match<TResult>(Func<TResult> onDisk, Func<TResult> onNative, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disk => onDisk(),
            _ when this == Native => onNative(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisk, Action onNative, Action<string> otherwise)
    {
        if (this == Disk) onDisk();
        else if (this == Native) onNative();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// If the nodes has EBS storage, indicates if the volume type is gp2 or gp3. Only applicable for data nodes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageVolumeType>))]
public sealed class StorageVolumeType : OpenStringEnum<StorageVolumeType>
{
    private StorageVolumeType(string value) : base(value)
    {
    }

    public static readonly StorageVolumeType Standard = new("standard");

    public static readonly StorageVolumeType Gp2 = new("gp2");

    public static readonly StorageVolumeType Io1 = new("io1");

    public static readonly StorageVolumeType Gp3 = new("gp3");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onGp2,
        Func<TResult> onIo1,
        Func<TResult> onGp3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Gp2 => onGp2(),
            _ when this == Io1 => onIo1(),
            _ when this == Gp3 => onGp3(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onGp2, Action onIo1, Action onGp3, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Gp2) onGp2();
        else if (this == Io1) onIo1();
        else if (this == Gp3) onGp3();
        else otherwise(Value);
    }
}

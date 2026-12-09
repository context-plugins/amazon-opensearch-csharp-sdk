using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The peer's role in the relationship, either PRIMARY or SECONDARY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeerRole>))]
public sealed class PeerRole : OpenStringEnum<PeerRole>
{
    private PeerRole(string value) : base(value)
    {
    }

    public static readonly PeerRole Primary = new("PRIMARY");

    public static readonly PeerRole Secondary = new("SECONDARY");

    public TResult Match<TResult>(Func<TResult> onPrimary,
        Func<TResult> onSecondary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Primary => onPrimary(),
            _ when this == Secondary => onSecondary(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrimary, Action onSecondary, Action<string> otherwise)
    {
        if (this == Primary) onPrimary();
        else if (this == Secondary) onSecondary();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the attribute that contains the backend role identifier (such as group name or group ID) in IAM Identity Center.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RolesKey>))]
public sealed class RolesKey : OpenStringEnum<RolesKey>
{
    private RolesKey(string value) : base(value)
    {
    }

    public static readonly RolesKey GroupName = new("GroupName");

    public static readonly RolesKey GroupId = new("GroupId");

    public TResult Match<TResult>(Func<TResult> onGroupName,
        Func<TResult> onGroupId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GroupName => onGroupName(),
            _ when this == GroupId => onGroupId(),
            _ => otherwise(Value)
        };

    public void Match(Action onGroupName, Action onGroupId, Action<string> otherwise)
    {
        if (this == GroupName) onGroupName();
        else if (this == GroupId) onGroupId();
        else otherwise(Value);
    }
}

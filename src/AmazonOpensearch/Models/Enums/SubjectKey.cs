using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Specifies the attribute that contains the subject identifier (such as username, user ID, or email) in IAM Identity Center.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubjectKey>))]
public sealed class SubjectKey : OpenStringEnum<SubjectKey>
{
    private SubjectKey(string value) : base(value)
    {
    }

    public static readonly SubjectKey UserName = new("UserName");

    public static readonly SubjectKey UserId = new("UserId");

    public static readonly SubjectKey Email = new("Email");

    public TResult Match<TResult>(Func<TResult> onUserName,
        Func<TResult> onUserId,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserName => onUserName(),
            _ when this == UserId => onUserId(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserName, Action onUserId, Action onEmail, Action<string> otherwise)
    {
        if (this == UserName) onUserName();
        else if (this == UserId) onUserId();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}

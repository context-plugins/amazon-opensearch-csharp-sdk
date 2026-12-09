using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of principal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalType>))]
public sealed class PrincipalType : OpenStringEnum<PrincipalType>
{
    private PrincipalType(string value) : base(value)
    {
    }

    public static readonly PrincipalType AwsAccount = new("AWS_ACCOUNT");

    public static readonly PrincipalType AwsService = new("AWS_SERVICE");

    public TResult Match<TResult>(Func<TResult> onAwsAccount,
        Func<TResult> onAwsService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsAccount => onAwsAccount(),
            _ when this == AwsService => onAwsService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsAccount, Action onAwsService, Action<string> otherwise)
    {
        if (this == AwsAccount) onAwsAccount();
        else if (this == AwsService) onAwsService();
        else otherwise(Value);
    }
}

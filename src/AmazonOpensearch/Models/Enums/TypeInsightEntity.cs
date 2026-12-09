using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of the entity. Possible values are Account and DomainName.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeInsightEntity>))]
public sealed class TypeInsightEntity : OpenStringEnum<TypeInsightEntity>
{
    private TypeInsightEntity(string value) : base(value)
    {
    }

    public static readonly TypeInsightEntity Account = new("Account");

    public static readonly TypeInsightEntity DomainName = new("DomainName");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onDomainName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == DomainName => onDomainName(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onDomainName, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == DomainName) onDomainName();
        else otherwise(Value);
    }
}

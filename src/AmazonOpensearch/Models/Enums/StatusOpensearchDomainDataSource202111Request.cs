using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the data source update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOpensearchDomainDataSource202111Request>))]
public sealed class StatusOpensearchDomainDataSource202111Request : OpenStringEnum<StatusOpensearchDomainDataSource202111Request>
{
    private StatusOpensearchDomainDataSource202111Request(string value) : base(value)
    {
    }

    public static readonly StatusOpensearchDomainDataSource202111Request Active = new("ACTIVE");

    public static readonly StatusOpensearchDomainDataSource202111Request Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDisabled, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}

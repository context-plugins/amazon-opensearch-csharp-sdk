using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The IAM principal who initiated the configuration change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InitiatedBy>))]
public sealed class InitiatedBy : OpenStringEnum<InitiatedBy>
{
    private InitiatedBy(string value) : base(value)
    {
    }

    public static readonly InitiatedBy Customer = new("CUSTOMER");

    public static readonly InitiatedBy Service = new("SERVICE");

    public TResult Match<TResult>(Func<TResult> onCustomer, Func<TResult> onService, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Customer => onCustomer(),
            _ when this == Service => onService(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomer, Action onService, Action<string> otherwise)
    {
        if (this == Customer) onCustomer();
        else if (this == Service) onService();
        else otherwise(Value);
    }
}

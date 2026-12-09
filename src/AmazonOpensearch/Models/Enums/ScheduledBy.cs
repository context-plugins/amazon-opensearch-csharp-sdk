using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Whether the action was scheduled manually (CUSTOMER, or by OpenSearch Service automatically (SYSTEM).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduledBy>))]
public sealed class ScheduledBy : OpenStringEnum<ScheduledBy>
{
    private ScheduledBy(string value) : base(value)
    {
    }

    public static readonly ScheduledBy Customer = new("CUSTOMER");

    public static readonly ScheduledBy System = new("SYSTEM");

    public TResult Match<TResult>(Func<TResult> onCustomer, Func<TResult> onSystem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Customer => onCustomer(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomer, Action onSystem, Action<string> otherwise)
    {
        if (this == Customer) onCustomer();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}

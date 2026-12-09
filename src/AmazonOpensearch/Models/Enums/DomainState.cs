using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current state of the domain. Processing - The domain has updates in progress. Active - Requested changes have been processed and deployed to the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainState>))]
public sealed class DomainState : OpenStringEnum<DomainState>
{
    private DomainState(string value) : base(value)
    {
    }

    public static readonly DomainState Active = new("Active");

    public static readonly DomainState Processing = new("Processing");

    public static readonly DomainState NotAvailable = new("NotAvailable");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onProcessing,
        Func<TResult> onNotAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Processing => onProcessing(),
            _ when this == NotAvailable => onNotAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onProcessing, Action onNotAvailable, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Processing) onProcessing();
        else if (this == NotAvailable) onNotAvailable();
        else otherwise(Value);
    }
}

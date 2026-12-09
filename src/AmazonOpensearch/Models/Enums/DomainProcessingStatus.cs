using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of any changes that are currently in progress for the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainProcessingStatus>))]
public sealed class DomainProcessingStatus : OpenStringEnum<DomainProcessingStatus>
{
    private DomainProcessingStatus(string value) : base(value)
    {
    }

    public static readonly DomainProcessingStatus Creating = new("Creating");

    public static readonly DomainProcessingStatus Active = new("Active");

    public static readonly DomainProcessingStatus Modifying = new("Modifying");

    public static readonly DomainProcessingStatus UpgradingEngineVersion = new("UpgradingEngineVersion");

    public static readonly DomainProcessingStatus UpdatingServiceSoftware = new("UpdatingServiceSoftware");

    public static readonly DomainProcessingStatus Isolated = new("Isolated");

    public static readonly DomainProcessingStatus Deleting = new("Deleting");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onModifying,
        Func<TResult> onUpgradingEngineVersion,
        Func<TResult> onUpdatingServiceSoftware,
        Func<TResult> onIsolated,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Modifying => onModifying(),
            _ when this == UpgradingEngineVersion => onUpgradingEngineVersion(),
            _ when this == UpdatingServiceSoftware => onUpdatingServiceSoftware(),
            _ when this == Isolated => onIsolated(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onModifying,
        Action onUpgradingEngineVersion,
        Action onUpdatingServiceSoftware,
        Action onIsolated,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Modifying) onModifying();
        else if (this == UpgradingEngineVersion) onUpgradingEngineVersion();
        else if (this == UpdatingServiceSoftware) onUpdatingServiceSoftware();
        else if (this == Isolated) onIsolated();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}

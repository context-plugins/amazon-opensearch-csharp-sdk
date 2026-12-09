using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Provides the OptionState for the Elasticsearch domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateEsOptionStatus>))]
public sealed class StateEsOptionStatus : OpenStringEnum<StateEsOptionStatus>
{
    private StateEsOptionStatus(string value) : base(value)
    {
    }

    public static readonly StateEsOptionStatus RequiresIndexDocuments = new("RequiresIndexDocuments");

    public static readonly StateEsOptionStatus Processing = new("Processing");

    public static readonly StateEsOptionStatus Active = new("Active");

    public TResult Match<TResult>(Func<TResult> onRequiresIndexDocuments,
        Func<TResult> onProcessing,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RequiresIndexDocuments => onRequiresIndexDocuments(),
            _ when this == Processing => onProcessing(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequiresIndexDocuments, Action onProcessing, Action onActive, Action<string> otherwise)
    {
        if (this == RequiresIndexDocuments) onRequiresIndexDocuments();
        else if (this == Processing) onProcessing();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}

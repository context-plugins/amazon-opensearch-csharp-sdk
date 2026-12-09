using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state of the entity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State RequiresIndexDocuments = new("RequiresIndexDocuments");

    public static readonly State Processing = new("Processing");

    public static readonly State Active = new("Active");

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

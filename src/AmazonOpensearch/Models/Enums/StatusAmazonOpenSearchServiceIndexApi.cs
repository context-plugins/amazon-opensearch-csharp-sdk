using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the index creation operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonOpenSearchServiceIndexApi>))]
public sealed class StatusAmazonOpenSearchServiceIndexApi : OpenStringEnum<StatusAmazonOpenSearchServiceIndexApi>
{
    private StatusAmazonOpenSearchServiceIndexApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonOpenSearchServiceIndexApi Created = new("CREATED");

    public static readonly StatusAmazonOpenSearchServiceIndexApi Updated = new("UPDATED");

    public static readonly StatusAmazonOpenSearchServiceIndexApi Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onUpdated,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Updated => onUpdated(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onUpdated, Action onDeleted, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Updated) onUpdated();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}

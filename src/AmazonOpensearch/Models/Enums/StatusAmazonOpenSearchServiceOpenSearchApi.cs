using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of an OpenSearch application. Possible values: CREATING, UPDATING, DELETING, FAILED, ACTIVE, and DELETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonOpenSearchServiceOpenSearchApi>))]
public sealed class StatusAmazonOpenSearchServiceOpenSearchApi : OpenStringEnum<StatusAmazonOpenSearchServiceOpenSearchApi>
{
    private StatusAmazonOpenSearchServiceOpenSearchApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonOpenSearchServiceOpenSearchApi Creating = new("CREATING");

    public static readonly StatusAmazonOpenSearchServiceOpenSearchApi Updating = new("UPDATING");

    public static readonly StatusAmazonOpenSearchServiceOpenSearchApi Deleting = new("DELETING");

    public static readonly StatusAmazonOpenSearchServiceOpenSearchApi Active = new("ACTIVE");

    public static readonly StatusAmazonOpenSearchServiceOpenSearchApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onActive,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

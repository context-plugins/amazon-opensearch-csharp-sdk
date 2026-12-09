using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonOpenSearchServiceDataSourceApi>))]
public sealed class StatusAmazonOpenSearchServiceDataSourceApi : OpenStringEnum<StatusAmazonOpenSearchServiceDataSourceApi>
{
    private StatusAmazonOpenSearchServiceDataSourceApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonOpenSearchServiceDataSourceApi Active = new("ACTIVE");

    public static readonly StatusAmazonOpenSearchServiceDataSourceApi Disabled = new("DISABLED");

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

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The Amazon Web Services service SP to grant access to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Service>))]
public sealed class Service : OpenStringEnum<Service>
{
    private Service(string value) : base(value)
    {
    }

    public static readonly Service ApplicationOpensearchserviceAmazonawsCom = new(
        "application.opensearchservice.amazonaws.com");

    public TResult Match<TResult>(Func<TResult> onApplicationOpensearchserviceAmazonawsCom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationOpensearchserviceAmazonawsCom => onApplicationOpensearchserviceAmazonawsCom(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationOpensearchserviceAmazonawsCom, Action<string> otherwise)
    {
        if (this == ApplicationOpensearchserviceAmazonawsCom) onApplicationOpensearchserviceAmazonawsCom();
        else otherwise(Value);
    }
}

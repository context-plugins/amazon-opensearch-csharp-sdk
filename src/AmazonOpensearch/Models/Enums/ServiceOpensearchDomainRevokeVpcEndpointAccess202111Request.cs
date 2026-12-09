using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The service SP to revoke access from.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceOpensearchDomainRevokeVpcEndpointAccess202111Request>))]
public sealed class ServiceOpensearchDomainRevokeVpcEndpointAccess202111Request : OpenStringEnum<ServiceOpensearchDomainRevokeVpcEndpointAccess202111Request>
{
    private ServiceOpensearchDomainRevokeVpcEndpointAccess202111Request(string value) : base(value)
    {
    }

    public static readonly ServiceOpensearchDomainRevokeVpcEndpointAccess202111Request ApplicationOpensearchserviceAmazonawsCom = new(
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

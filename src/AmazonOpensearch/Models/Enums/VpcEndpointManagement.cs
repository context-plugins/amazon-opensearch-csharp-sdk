using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Defines whether you or Amazon OpenSearch Ingestion service create and manage the VPC endpoint configured for the pipeline.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpcEndpointManagement>))]
public sealed class VpcEndpointManagement : OpenStringEnum<VpcEndpointManagement>
{
    private VpcEndpointManagement(string value) : base(value)
    {
    }

    public static readonly VpcEndpointManagement Customer = new("CUSTOMER");

    public static readonly VpcEndpointManagement Service = new("SERVICE");

    public TResult Match<TResult>(Func<TResult> onCustomer, Func<TResult> onService, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Customer => onCustomer(),
            _ when this == Service => onService(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomer, Action onService, Action<string> otherwise)
    {
        if (this == Customer) onCustomer();
        else if (this == Service) onService();
        else otherwise(Value);
    }
}

using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the PurchaseReservedInstanceOffering operation.
/// </summary>
public sealed record PurchaseReservedInstanceOfferingRequest
{
    public OpensearchPurchaseReservedInstanceOffering202111Request? Body { get; init; }
}

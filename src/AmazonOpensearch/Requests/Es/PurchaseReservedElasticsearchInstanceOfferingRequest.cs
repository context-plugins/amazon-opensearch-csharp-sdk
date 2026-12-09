using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the PurchaseReservedElasticsearchInstanceOffering operation.
/// </summary>
public sealed record PurchaseReservedElasticsearchInstanceOfferingRequest
{
    public EsPurchaseReservedInstanceOffering201511Request? Body { get; init; }
}

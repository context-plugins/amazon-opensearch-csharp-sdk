namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListElasticsearchInstanceTypes operation.
/// </summary>
public sealed record ListElasticsearchInstanceTypesRequest
{
    /// <summary>
    /// Version of Elasticsearch for which list of supported elasticsearch instance types are needed.
    /// </summary>
    public required string ElasticsearchVersion { get; init; }

    /// <summary>
    /// DomainName represents the name of the Domain that we are trying to modify. This should be present only if we are querying for list of available Elasticsearch instance types when modifying existing domain.
    /// </summary>
    public string? DomainName { get; init; }

    /// <summary>
    /// Set this value to limit the number of results returned. Value provided must be greater than 30 else it wont be honored.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// NextToken should be sent in case if earlier API call produced result containing NextToken. It is used for pagination.
    /// </summary>
    public string? NextToken { get; init; }
}

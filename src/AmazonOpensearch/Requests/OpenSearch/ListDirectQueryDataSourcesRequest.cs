namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListDirectQueryDataSources operation.
/// </summary>
public sealed record ListDirectQueryDataSourcesRequest
{
    public string? Nexttoken { get; init; }
}

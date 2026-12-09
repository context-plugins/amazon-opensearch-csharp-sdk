namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListElasticsearchVersions operation.
/// </summary>
public sealed record ListElasticsearchVersionsRequest
{
    /// <summary>
    /// Set this value to limit the number of results returned. Value provided must be greater than 10 else it wont be honored.
    /// </summary>
    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }
}

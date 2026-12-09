using System.Collections.Generic;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    public string? NextToken { get; init; }

    /// <summary>
    /// Filters the list of OpenSearch applications by status. Possible values: CREATING, UPDATING, DELETING, FAILED, ACTIVE, and DELETED.
    /// </summary>
    public IReadOnlyList<StatusListApplications>? Statuses { get; init; }

    public int? MaxResults { get; init; }
}

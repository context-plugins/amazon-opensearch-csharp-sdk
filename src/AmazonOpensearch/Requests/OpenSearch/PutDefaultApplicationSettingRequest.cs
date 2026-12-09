using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the PutDefaultApplicationSetting operation.
/// </summary>
public sealed record PutDefaultApplicationSettingRequest
{
    public OpensearchDefaultApplicationSetting202111Request? Body { get; init; }
}

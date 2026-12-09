using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record DeploymentStrategyOptions
{
    /// <summary>
    /// Specifies the deployment strategy for the domain. Valid values are Default and CapacityOptimized.
    /// </summary>
    [JsonPropertyName("DeploymentStrategy")]
    public required DeploymentStrategy DeploymentStrategy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

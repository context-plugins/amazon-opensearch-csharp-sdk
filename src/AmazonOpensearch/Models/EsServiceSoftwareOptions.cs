using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsServiceSoftwareOptions
{
    /// <summary>
    /// The current service software version that is present on the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    /// <summary>
    /// The new service software version if one is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewVersion")]
    public string? NewVersion { get; init; }

    /// <summary>
    /// True if you are able to update you service software version. False if you are not able to update your service software version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateAvailable")]
    public bool? UpdateAvailable { get; init; }

    /// <summary>
    /// True if you are able to cancel your service software version update. False if you are not able to cancel your service software version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cancellable")]
    public bool? Cancellable { get; init; }

    /// <summary>
    /// The status of your service software update. This field can take the following values: ELIGIBLE, PENDING_UPDATE, IN_PROGRESS, COMPLETED, and NOT_ELIGIBLE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateStatus")]
    public UpdateStatus? UpdateStatus { get; init; }

    /// <summary>
    /// The description of the UpdateStatus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Timestamp, in Epoch time, until which you can manually request a service software update. After this date, we automatically update your service software.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedUpdateDate")]
    public DateTimeOffset? AutomatedUpdateDate { get; init; }

    /// <summary>
    /// True if a service software is never automatically updated. False if a service software is automatically updated after AutomatedUpdateDate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionalDeployment")]
    public bool? OptionalDeployment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

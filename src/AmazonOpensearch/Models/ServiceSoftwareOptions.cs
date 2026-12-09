using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ServiceSoftwareOptions
{
    /// <summary>
    /// The current service software version present on the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentVersion")]
    public string? CurrentVersion { get; init; }

    /// <summary>
    /// The new service software version, if one is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewVersion")]
    public string? NewVersion { get; init; }

    /// <summary>
    /// True if you're able to update your service software version. False if you can't update your service software version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateAvailable")]
    public bool? UpdateAvailable { get; init; }

    /// <summary>
    /// True if you're able to cancel your service software version update. False if you can't cancel your service software update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cancellable")]
    public bool? Cancellable { get; init; }

    /// <summary>
    /// The status of your service software update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateStatus")]
    public UpdateStatusAmazonOpenSearchServiceOpenSearchApi? UpdateStatus { get; init; }

    /// <summary>
    /// A description of the service software update status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp, in Epoch time, until which you can manually request a service software update. After this date, we automatically update your service software.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedUpdateDate")]
    public DateTimeOffset? AutomatedUpdateDate { get; init; }

    /// <summary>
    /// True if a service software is never automatically updated. False if a service software is automatically updated after the automated update date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionalDeployment")]
    public bool? OptionalDeployment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

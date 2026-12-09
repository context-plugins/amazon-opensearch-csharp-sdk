using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ScheduledAction
{
    /// <summary>
    /// The unique identifier of the scheduled action.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of action that will be taken on the domain.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeScheduledAction Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The severity of the action.
    /// </summary>
    [JsonPropertyName("Severity")]
    public required SeverityScheduledAction Severity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the change is scheduled to happen.
    /// </summary>
    [JsonPropertyName("ScheduledTime")]
    public required int ScheduledTime { get; init; }

    /// <summary>
    /// A description of the action to be taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Whether the action was scheduled manually (CUSTOMER, or by OpenSearch Service automatically (SYSTEM).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledBy")]
    public ScheduledBy? ScheduledBy { get; init; }

    /// <summary>
    /// The current status of the scheduled action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusScheduledAction? Status { get; init; }

    /// <summary>
    /// Whether the action is required or optional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mandatory")]
    public bool? Mandatory { get; init; }

    /// <summary>
    /// Whether or not the scheduled action is cancellable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cancellable")]
    public bool? Cancellable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

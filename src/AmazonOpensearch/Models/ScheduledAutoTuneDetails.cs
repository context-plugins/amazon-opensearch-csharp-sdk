using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ScheduledAutoTuneDetails
{
    /// <summary>
    /// The date and time when the Auto-Tune action is scheduled for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Date")]
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// The type of Auto-Tune action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionType")]
    public ActionType? ActionType { get; init; }

    /// <summary>
    /// A description of the Auto-Tune action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public string? Action { get; init; }

    /// <summary>
    /// The severity of the Auto-Tune action. Valid values are LOW, MEDIUM, and HIGH.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public SeverityAmazonOpenSearchServiceEsApi? Severity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

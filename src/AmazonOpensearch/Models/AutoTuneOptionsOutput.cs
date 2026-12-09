using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record AutoTuneOptionsOutput
{
    /// <summary>
    /// The current state of Auto-Tune on the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAutoTuneStatus? State { get; init; }

    /// <summary>
    /// Any errors that occurred while enabling or disabling Auto-Tune.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Whether the domain's off-peak window will be used to deploy Auto-Tune changes rather than a maintenance schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseOffPeakWindow")]
    public bool? UseOffPeakWindow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

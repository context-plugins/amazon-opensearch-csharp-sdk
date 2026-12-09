using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsAutoTune
{
    /// <summary>
    /// Specifies Auto-Tune type. Valid value is SCHEDULED_ACTION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneType")]
    public AutoTuneTypeEsAutoTune? AutoTuneType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneDetails")]
    public AutoTuneDetails? AutoTuneDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

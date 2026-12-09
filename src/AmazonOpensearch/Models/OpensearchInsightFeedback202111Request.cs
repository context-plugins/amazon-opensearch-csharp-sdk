using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record OpensearchInsightFeedback202111Request
{
    [JsonPropertyName("Entity")]
    public required InsightFeedbackEntity Entity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the insight for which to submit feedback.
    /// </summary>
    [JsonPropertyName("InsightId")]
    public required string InsightId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The thumbs up or thumbs down feedback for the insight. Possible values are Up and Down.
    /// </summary>
    [JsonPropertyName("Thumbs")]
    public required Thumbs Thumbs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional text feedback providing additional details about the insight. Maximum length is 1000 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeedbackText")]
    public string? FeedbackText { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

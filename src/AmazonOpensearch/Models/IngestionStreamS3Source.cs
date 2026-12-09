using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record IngestionStreamS3Source
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon SQS queue that receives Amazon S3 event notifications for the source buckets.
    /// </summary>
    [JsonPropertyName("sqsArn")]
    public required string SqsArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The configuration for each Amazon S3 bucket that the ingestion stream ingests data from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buckets")]
    public IReadOnlyList<StreamBucketConfig>? Buckets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestionStreamS3Source? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SqsArn.ValueEquals(other.SqsArn)
            && Buckets.ValueEquals(other.Buckets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SqsArn);
        hash.AddValue(Buckets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

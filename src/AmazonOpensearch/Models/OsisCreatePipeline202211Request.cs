using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OsisCreatePipeline202211Request
{
    /// <summary>
    /// The name of the OpenSearch Ingestion pipeline to create. Pipeline names are unique across the pipelines owned by an account within an Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("PipelineName")]
    public required string PipelineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum pipeline capacity, in Ingestion Compute Units (ICUs).
    /// </summary>
    [JsonPropertyName("MinUnits")]
    public required int MinUnits { get; init; }

    /// <summary>
    /// The maximum pipeline capacity, in Ingestion Compute Units (ICUs).
    /// </summary>
    [JsonPropertyName("MaxUnits")]
    public required int MaxUnits { get; init; }

    /// <summary>
    /// The pipeline configuration in YAML format. The command accepts the pipeline configuration as a string or within a .yaml file. If you provide the configuration as a string, each new line must be escaped with \n.
    /// </summary>
    [JsonPropertyName("PipelineConfigurationBody")]
    public required string PipelineConfigurationBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public LogPublishingOptions? LogPublishingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcOptions")]
    public VpcOptionsAmazonOpenSearchServiceOsisApi? VpcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferOptions")]
    public BufferOptions? BufferOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public OsisEncryptionAtRestOptions? EncryptionAtRestOptions { get; init; }

    /// <summary>
    /// List of tags to add to the pipeline upon creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<OsisTag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that grants the pipeline permission to access Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineRoleArn")]
    public string? PipelineRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OsisCreatePipeline202211Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineName.ValueEquals(other.PipelineName)
            && MinUnits.ValueEquals(other.MinUnits)
            && MaxUnits.ValueEquals(other.MaxUnits)
            && PipelineConfigurationBody.ValueEquals(other.PipelineConfigurationBody)
            && LogPublishingOptions.ValueEquals(other.LogPublishingOptions)
            && VpcOptions.ValueEquals(other.VpcOptions)
            && BufferOptions.ValueEquals(other.BufferOptions)
            && EncryptionAtRestOptions.ValueEquals(other.EncryptionAtRestOptions)
            && Tags.ValueEquals(other.Tags)
            && PipelineRoleArn.ValueEquals(other.PipelineRoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineName);
        hash.AddValue(MinUnits);
        hash.AddValue(MaxUnits);
        hash.AddValue(PipelineConfigurationBody);
        hash.AddValue(LogPublishingOptions);
        hash.AddValue(VpcOptions);
        hash.AddValue(BufferOptions);
        hash.AddValue(EncryptionAtRestOptions);
        hash.AddValue(Tags);
        hash.AddValue(PipelineRoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record Pipeline
{
    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineName")]
    public string? PipelineName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineArn")]
    public string? PipelineArn { get; init; }

    /// <summary>
    /// The minimum pipeline capacity, in Ingestion Compute Units (ICUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinUnits")]
    public int? MinUnits { get; init; }

    /// <summary>
    /// The maximum pipeline capacity, in Ingestion Compute Units (ICUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxUnits")]
    public int? MaxUnits { get; init; }

    /// <summary>
    /// The current status of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusCreatingUpdating? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public PipelineStatusReason? StatusReason { get; init; }

    /// <summary>
    /// The Data Prepper pipeline configuration in YAML format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineConfigurationBody")]
    public string? PipelineConfigurationBody { get; init; }

    /// <summary>
    /// The date and time when the pipeline was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The date and time when the pipeline was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The ingestion endpoints for the pipeline, which you can send data to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestEndpointUrls")]
    public IReadOnlyList<string>? IngestEndpointUrls { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public LogPublishingOptions? LogPublishingOptions { get; init; }

    /// <summary>
    /// The VPC interface endpoints that have access to the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpoints")]
    public IReadOnlyList<OsisVpcEndpoint>? VpcEndpoints { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferOptions")]
    public BufferOptions? BufferOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public OsisEncryptionAtRestOptions? EncryptionAtRestOptions { get; init; }

    /// <summary>
    /// The VPC endpoint service name for the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointService")]
    public string? VpcEndpointService { get; init; }

    /// <summary>
    /// A list of VPC endpoints that OpenSearch Ingestion has created to other Amazon Web Services services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceVpcEndpoints")]
    public IReadOnlyList<ServiceVpcEndpoint>? ServiceVpcEndpoints { get; init; }

    /// <summary>
    /// Destinations to which the pipeline writes data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<PipelineDestination>? Destinations { get; init; }

    /// <summary>
    /// A list of tags associated with the given pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<OsisTag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that the pipeline uses to access AWS resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineRoleArn")]
    public string? PipelineRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Pipeline? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineName.ValueEquals(other.PipelineName)
            && PipelineArn.ValueEquals(other.PipelineArn)
            && MinUnits.ValueEquals(other.MinUnits)
            && MaxUnits.ValueEquals(other.MaxUnits)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && PipelineConfigurationBody.ValueEquals(other.PipelineConfigurationBody)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && IngestEndpointUrls.ValueEquals(other.IngestEndpointUrls)
            && LogPublishingOptions.ValueEquals(other.LogPublishingOptions)
            && VpcEndpoints.ValueEquals(other.VpcEndpoints)
            && BufferOptions.ValueEquals(other.BufferOptions)
            && EncryptionAtRestOptions.ValueEquals(other.EncryptionAtRestOptions)
            && VpcEndpointService.ValueEquals(other.VpcEndpointService)
            && ServiceVpcEndpoints.ValueEquals(other.ServiceVpcEndpoints)
            && Destinations.ValueEquals(other.Destinations)
            && Tags.ValueEquals(other.Tags)
            && PipelineRoleArn.ValueEquals(other.PipelineRoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineName);
        hash.AddValue(PipelineArn);
        hash.AddValue(MinUnits);
        hash.AddValue(MaxUnits);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(PipelineConfigurationBody);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(IngestEndpointUrls);
        hash.AddValue(LogPublishingOptions);
        hash.AddValue(VpcEndpoints);
        hash.AddValue(BufferOptions);
        hash.AddValue(EncryptionAtRestOptions);
        hash.AddValue(VpcEndpointService);
        hash.AddValue(ServiceVpcEndpoints);
        hash.AddValue(Destinations);
        hash.AddValue(Tags);
        hash.AddValue(PipelineRoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

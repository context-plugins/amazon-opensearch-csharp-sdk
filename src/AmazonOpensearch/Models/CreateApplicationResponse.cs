using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CreateApplicationResponse
{
    /// <summary>
    /// The unique identifier assigned to the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The data sources linked to the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSources")]
    public IReadOnlyList<DataSource>? DataSources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamIdentityCenterOptions")]
    public IamIdentityCenterOptions? IamIdentityCenterOptions { get; init; }

    /// <summary>
    /// Configuration settings for the OpenSearch application, including administrative options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appConfigs")]
    public IReadOnlyList<AppConfig>? AppConfigs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    /// <summary>
    /// The timestamp indicating when the OpenSearch application was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the application's data at rest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateApplicationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && DataSources.ValueEquals(other.DataSources)
            && IamIdentityCenterOptions.ValueEquals(other.IamIdentityCenterOptions)
            && AppConfigs.ValueEquals(other.AppConfigs)
            && TagList.ValueEquals(other.TagList)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(DataSources);
        hash.AddValue(IamIdentityCenterOptions);
        hash.AddValue(AppConfigs);
        hash.AddValue(TagList);
        hash.AddValue(CreatedAt);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsDomain201511Request
{
    /// <summary>
    /// The name of the Elasticsearch domain that you are creating. Domain names are unique across the domains owned by an account within an AWS region. Domain names must start with a lowercase letter and can contain the following characters: a-z (lowercase), 0-9, and - (hyphen).
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// String of format X.Y to specify version for the Elasticsearch domain eg. "1.5" or "2.3". For more information, see Creating Elasticsearch Domains in the Amazon Elasticsearch Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchVersion")]
    public string? ElasticsearchVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchClusterConfig")]
    public ElasticsearchClusterConfig? ElasticsearchClusterConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSOptions")]
    public EsEbsOptions? EbsOptions { get; init; }

    /// <summary>
    /// IAM access policy as a JSON-formatted string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPolicies")]
    public string? AccessPolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotOptions")]
    public EsSnapshotOptions? SnapshotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCOptions")]
    public EsVpcOptions? VpcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoOptions")]
    public EsCognitoOptions? CognitoOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public EsEncryptionAtRestOptions? EncryptionAtRestOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeToNodeEncryptionOptions")]
    public EsNodeToNodeEncryptionOptions? NodeToNodeEncryptionOptions { get; init; }

    /// <summary>
    /// Option to allow references to indices in an HTTP request body. Must be false when configuring access to individual sub-resources. By default, the value is true. See Configuration Advanced Options for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public IReadOnlyDictionary<string, string>? AdvancedOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Map of LogType and LogPublishingOption, each containing options to publish a given type of Elasticsearch log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public IReadOnlyDictionary<string, EsLogPublishingOption>? LogPublishingOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainEndpointOptions")]
    public EsDomainEndpointOptions? DomainEndpointOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedSecurityOptions")]
    public EsAdvancedSecurityOptionsInput? AdvancedSecurityOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneOptions")]
    public EsAutoTuneOptionsInput? AutoTuneOptions { get; init; }

    /// <summary>
    /// A list of Tag added during domain creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<EsTag>? TagList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStrategyOptions")]
    public DeploymentStrategyOptions? DeploymentStrategyOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedSnapshotPauseOptions")]
    public AutomatedSnapshotPauseRequestOptions? AutomatedSnapshotPauseOptions { get; init; }

    /// <summary>
    /// The primary use case for the domain. For valid values, see DomainUseCase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCase")]
    public UseCaseVariantHyrigb? UseCase { get; init; }

    /// <summary>
    /// The engine mode for the domain. For valid values and requirements, see DomainEngineMode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineMode")]
    public EngineModeVariantHonqya? EngineMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsDomain201511Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && ElasticsearchVersion.ValueEquals(other.ElasticsearchVersion)
            && ElasticsearchClusterConfig.ValueEquals(other.ElasticsearchClusterConfig)
            && EbsOptions.ValueEquals(other.EbsOptions)
            && AccessPolicies.ValueEquals(other.AccessPolicies)
            && SnapshotOptions.ValueEquals(other.SnapshotOptions)
            && VpcOptions.ValueEquals(other.VpcOptions)
            && CognitoOptions.ValueEquals(other.CognitoOptions)
            && EncryptionAtRestOptions.ValueEquals(other.EncryptionAtRestOptions)
            && NodeToNodeEncryptionOptions.ValueEquals(other.NodeToNodeEncryptionOptions)
            && AdvancedOptions.ValueEquals(other.AdvancedOptions)
            && LogPublishingOptions.ValueEquals(other.LogPublishingOptions)
            && DomainEndpointOptions.ValueEquals(other.DomainEndpointOptions)
            && AdvancedSecurityOptions.ValueEquals(other.AdvancedSecurityOptions)
            && AutoTuneOptions.ValueEquals(other.AutoTuneOptions)
            && TagList.ValueEquals(other.TagList)
            && DeploymentStrategyOptions.ValueEquals(other.DeploymentStrategyOptions)
            && AutomatedSnapshotPauseOptions.ValueEquals(other.AutomatedSnapshotPauseOptions)
            && UseCase.ValueEquals(other.UseCase)
            && EngineMode.ValueEquals(other.EngineMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(ElasticsearchVersion);
        hash.AddValue(ElasticsearchClusterConfig);
        hash.AddValue(EbsOptions);
        hash.AddValue(AccessPolicies);
        hash.AddValue(SnapshotOptions);
        hash.AddValue(VpcOptions);
        hash.AddValue(CognitoOptions);
        hash.AddValue(EncryptionAtRestOptions);
        hash.AddValue(NodeToNodeEncryptionOptions);
        hash.AddValue(AdvancedOptions);
        hash.AddValue(LogPublishingOptions);
        hash.AddValue(DomainEndpointOptions);
        hash.AddValue(AdvancedSecurityOptions);
        hash.AddValue(AutoTuneOptions);
        hash.AddValue(TagList);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AutomatedSnapshotPauseOptions);
        hash.AddValue(UseCase);
        hash.AddValue(EngineMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

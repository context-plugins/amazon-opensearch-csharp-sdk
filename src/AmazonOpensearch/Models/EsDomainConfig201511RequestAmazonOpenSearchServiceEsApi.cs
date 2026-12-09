using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsDomainConfig201511RequestAmazonOpenSearchServiceEsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchClusterConfig")]
    public ElasticsearchClusterConfig? ElasticsearchClusterConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSOptions")]
    public EsEbsOptions? EbsOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotOptions")]
    public EsSnapshotOptions? SnapshotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCOptions")]
    public EsVpcOptions? VpcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoOptions")]
    public EsCognitoOptions? CognitoOptions { get; init; }

    /// <summary>
    /// Modifies the advanced option to allow references to indices in an HTTP request body. Must be false when configuring access to individual sub-resources. By default, the value is true. See Configuration Advanced Options for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public IReadOnlyDictionary<string, string>? AdvancedOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// IAM access policy as a JSON-formatted string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPolicies")]
    public string? AccessPolicies { get; init; }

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
    [JsonPropertyName("NodeToNodeEncryptionOptions")]
    public EsNodeToNodeEncryptionOptions? NodeToNodeEncryptionOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public EsEncryptionAtRestOptions? EncryptionAtRestOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneOptions")]
    public EsAutoTuneOptionsAmazonOpenSearchServiceEsApi? AutoTuneOptions { get; init; }

    /// <summary>
    /// This flag, when set to True, specifies whether the UpdateElasticsearchDomain request should return the results of validation checks without actually applying the change. This flag, when set to True, specifies the deployment mechanism through which the update shall be applied on the domain. This will not actually perform the Update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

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

    public virtual bool Equals(EsDomainConfig201511RequestAmazonOpenSearchServiceEsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ElasticsearchClusterConfig.ValueEquals(other.ElasticsearchClusterConfig)
            && EbsOptions.ValueEquals(other.EbsOptions)
            && SnapshotOptions.ValueEquals(other.SnapshotOptions)
            && VpcOptions.ValueEquals(other.VpcOptions)
            && CognitoOptions.ValueEquals(other.CognitoOptions)
            && AdvancedOptions.ValueEquals(other.AdvancedOptions)
            && AccessPolicies.ValueEquals(other.AccessPolicies)
            && LogPublishingOptions.ValueEquals(other.LogPublishingOptions)
            && DomainEndpointOptions.ValueEquals(other.DomainEndpointOptions)
            && AdvancedSecurityOptions.ValueEquals(other.AdvancedSecurityOptions)
            && NodeToNodeEncryptionOptions.ValueEquals(other.NodeToNodeEncryptionOptions)
            && EncryptionAtRestOptions.ValueEquals(other.EncryptionAtRestOptions)
            && AutoTuneOptions.ValueEquals(other.AutoTuneOptions)
            && DryRun.ValueEquals(other.DryRun)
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
        hash.AddValue(ElasticsearchClusterConfig);
        hash.AddValue(EbsOptions);
        hash.AddValue(SnapshotOptions);
        hash.AddValue(VpcOptions);
        hash.AddValue(CognitoOptions);
        hash.AddValue(AdvancedOptions);
        hash.AddValue(AccessPolicies);
        hash.AddValue(LogPublishingOptions);
        hash.AddValue(DomainEndpointOptions);
        hash.AddValue(AdvancedSecurityOptions);
        hash.AddValue(NodeToNodeEncryptionOptions);
        hash.AddValue(EncryptionAtRestOptions);
        hash.AddValue(AutoTuneOptions);
        hash.AddValue(DryRun);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AutomatedSnapshotPauseOptions);
        hash.AddValue(UseCase);
        hash.AddValue(EngineMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

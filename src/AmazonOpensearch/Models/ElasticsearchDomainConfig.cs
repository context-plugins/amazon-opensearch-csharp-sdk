using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record ElasticsearchDomainConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchVersion")]
    public ElasticsearchVersionStatus? ElasticsearchVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchClusterConfig")]
    public ElasticsearchClusterConfigStatus? ElasticsearchClusterConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSOptions")]
    public EbsOptionsStatus? EbsOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPolicies")]
    public EsAccessPoliciesStatus? AccessPolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotOptions")]
    public SnapshotOptionsStatus? SnapshotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCOptions")]
    public VpcDerivedInfoStatus? VpcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoOptions")]
    public CognitoOptionsStatus? CognitoOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public EncryptionAtRestOptionsStatus? EncryptionAtRestOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeToNodeEncryptionOptions")]
    public NodeToNodeEncryptionOptionsStatus? NodeToNodeEncryptionOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public EsAdvancedOptionsStatus? AdvancedOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public EsLogPublishingOptionsStatus? LogPublishingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainEndpointOptions")]
    public DomainEndpointOptionsStatus? DomainEndpointOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedSecurityOptions")]
    public AdvancedSecurityOptionsStatus? AdvancedSecurityOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneOptions")]
    public AutoTuneOptionsStatus? AutoTuneOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeProgressDetails")]
    public EsChangeProgressDetails? ChangeProgressDetails { get; init; }

    /// <summary>
    /// Information about the domain properties that are currently being modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifyingProperties")]
    public IReadOnlyList<ModifyingProperties>? ModifyingProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStrategyOptions")]
    public DeploymentStrategyOptionsStatus? DeploymentStrategyOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedSnapshotPauseOptions")]
    public AutomatedSnapshotPauseOptionsStatus? AutomatedSnapshotPauseOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCase")]
    public UseCaseStatus? UseCase { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineMode")]
    public EngineModeStatus? EngineMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ElasticsearchDomainConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ElasticsearchVersion.ValueEquals(other.ElasticsearchVersion)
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
            && ChangeProgressDetails.ValueEquals(other.ChangeProgressDetails)
            && ModifyingProperties.ValueEquals(other.ModifyingProperties)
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
        hash.AddValue(ChangeProgressDetails);
        hash.AddValue(ModifyingProperties);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AutomatedSnapshotPauseOptions);
        hash.AddValue(UseCase);
        hash.AddValue(EngineMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

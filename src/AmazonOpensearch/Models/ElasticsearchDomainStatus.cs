using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ElasticsearchDomainStatus
{
    /// <summary>
    /// The unique identifier for the specified Elasticsearch domain.
    /// </summary>
    [JsonPropertyName("DomainId")]
    public required string DomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of an Elasticsearch domain. Domain names are unique across the domains owned by an account within an AWS region. Domain names start with a letter or number and can contain the following characters: a-z (lowercase), 0-9, and - (hyphen).
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon resource name (ARN) of an Elasticsearch domain. See Identifiers for IAM Entities in Using AWS Identity and Access Management for more information.
    /// </summary>
    [JsonPropertyName("ARN")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The domain creation status. True if the creation of an Elasticsearch domain is complete. False if domain creation is still in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public bool? Created { get; init; }

    /// <summary>
    /// The domain deletion status. True if a delete request has been received for the domain but resource cleanup is still in progress. False if the domain has not been deleted. Once domain deletion is complete, the status of the domain is no longer returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// The Elasticsearch domain endpoint that you use to submit index and search requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// Map containing the Elasticsearch domain endpoints used to submit index and search requests. Example key, value: 'vpc','vpc-endpoint-h2dsd34efgyghrtguk5gt6j2foh4.us-east-1.es.amazonaws.com'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoints")]
    public IReadOnlyDictionary<string, string>? Endpoints
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the Elasticsearch domain configuration. True if Amazon Elasticsearch Service is processing configuration changes. False if the configuration is active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Processing")]
    public bool? Processing { get; init; }

    /// <summary>
    /// The status of an Elasticsearch domain version upgrade. True if Amazon Elasticsearch Service is undergoing a version upgrade. False if the configuration is active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeProcessing")]
    public bool? UpgradeProcessing { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchVersion")]
    public string? ElasticsearchVersion { get; init; }

    [JsonPropertyName("ElasticsearchClusterConfig")]
    public required ElasticsearchClusterConfig ElasticsearchClusterConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public EsVpcDerivedInfo? VpcOptions { get; init; }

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
    /// Specifies the status of the AdvancedOptions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public IReadOnlyDictionary<string, string>? AdvancedOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Log publishing options for the given domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public IReadOnlyDictionary<string, EsLogPublishingOption>? LogPublishingOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceSoftwareOptions")]
    public EsServiceSoftwareOptions? ServiceSoftwareOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainEndpointOptions")]
    public EsDomainEndpointOptions? DomainEndpointOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedSecurityOptions")]
    public EsAdvancedSecurityOptions? AdvancedSecurityOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneOptions")]
    public EsAutoTuneOptionsOutput? AutoTuneOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeProgressDetails")]
    public EsChangeProgressDetails? ChangeProgressDetails { get; init; }

    /// <summary>
    /// The status of any changes that are currently in progress for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainProcessingStatus")]
    public DomainProcessingStatus? DomainProcessingStatus { get; init; }

    /// <summary>
    /// Information about the domain properties that are currently being modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifyingProperties")]
    public IReadOnlyList<ModifyingProperties>? ModifyingProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStrategyOptions")]
    public DeploymentStrategyOptions? DeploymentStrategyOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedSnapshotPauseOptions")]
    public AutomatedSnapshotPauseOptions? AutomatedSnapshotPauseOptions { get; init; }

    /// <summary>
    /// The primary use case for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCase")]
    public UseCaseAmazonOpenSearchServiceEsApi? UseCase { get; init; }

    /// <summary>
    /// The engine mode for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineMode")]
    public EngineModeAmazonOpenSearchServiceEsApi? EngineMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ElasticsearchDomainStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainId.ValueEquals(other.DomainId)
            && DomainName.ValueEquals(other.DomainName)
            && Arn.ValueEquals(other.Arn)
            && Created.ValueEquals(other.Created)
            && Deleted.ValueEquals(other.Deleted)
            && Endpoint.ValueEquals(other.Endpoint)
            && Endpoints.ValueEquals(other.Endpoints)
            && Processing.ValueEquals(other.Processing)
            && UpgradeProcessing.ValueEquals(other.UpgradeProcessing)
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
            && ServiceSoftwareOptions.ValueEquals(other.ServiceSoftwareOptions)
            && DomainEndpointOptions.ValueEquals(other.DomainEndpointOptions)
            && AdvancedSecurityOptions.ValueEquals(other.AdvancedSecurityOptions)
            && AutoTuneOptions.ValueEquals(other.AutoTuneOptions)
            && ChangeProgressDetails.ValueEquals(other.ChangeProgressDetails)
            && DomainProcessingStatus.ValueEquals(other.DomainProcessingStatus)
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
        hash.AddValue(DomainId);
        hash.AddValue(DomainName);
        hash.AddValue(Arn);
        hash.AddValue(Created);
        hash.AddValue(Deleted);
        hash.AddValue(Endpoint);
        hash.AddValue(Endpoints);
        hash.AddValue(Processing);
        hash.AddValue(UpgradeProcessing);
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
        hash.AddValue(ServiceSoftwareOptions);
        hash.AddValue(DomainEndpointOptions);
        hash.AddValue(AdvancedSecurityOptions);
        hash.AddValue(AutoTuneOptions);
        hash.AddValue(ChangeProgressDetails);
        hash.AddValue(DomainProcessingStatus);
        hash.AddValue(ModifyingProperties);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AutomatedSnapshotPauseOptions);
        hash.AddValue(UseCase);
        hash.AddValue(EngineMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record OpensearchDomain202111Request
{
    /// <summary>
    /// Name of the OpenSearch Service domain to create. Domain names are unique across the domains owned by an account within an Amazon Web Services Region.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// String of format Elasticsearch_X.Y or OpenSearch_X.Y to specify the engine version for the OpenSearch Service domain. For example, OpenSearch_1.0 or Elasticsearch_7.9. For more information, see Creating and managing Amazon OpenSearch Service domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterConfig")]
    public ClusterConfig? ClusterConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSOptions")]
    public EbsOptions? EbsOptions { get; init; }

    /// <summary>
    /// Identity and Access Management (IAM) policy document specifying the access policies for the new domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPolicies")]
    public string? AccessPolicies { get; init; }

    /// <summary>
    /// Specify either dual stack or IPv4 as your IP address type. Dual stack allows you to share domain resources across IPv4 and IPv6 address types, and is the recommended option. If you set your IP address type to dual stack, you can't change your address type later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IPAddressType")]
    public IpAddressTypeOpensearchDomain202111Request? IpAddressType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotOptions")]
    public SnapshotOptions? SnapshotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCOptions")]
    public VpcOptions? VpcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoOptions")]
    public CognitoOptions? CognitoOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public EncryptionAtRestOptions? EncryptionAtRestOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeToNodeEncryptionOptions")]
    public NodeToNodeEncryptionOptions? NodeToNodeEncryptionOptions { get; init; }

    /// <summary>
    /// Key-value pairs to specify advanced configuration options. The following key-value pairs are supported: "rest.action.multi.allow_explicit_index": "true" | "false" - Note the use of a string rather than a boolean. Specifies whether explicit references to indexes are allowed inside the body of HTTP requests. If you want to configure access policies for domain sub-resources, such as specific indexes and domain APIs, you must disable this property. Default is true. "indices.fielddata.cache.size": "80" - Note the use of a string rather than a boolean. Specifies the percentage of heap space allocate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public IReadOnlyDictionary<string, string>? AdvancedOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Key-value pairs to configure log publishing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public IReadOnlyDictionary<string, LogPublishingOption>? LogPublishingOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainEndpointOptions")]
    public DomainEndpointOptions? DomainEndpointOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedSecurityOptions")]
    public AdvancedSecurityOptionsInput? AdvancedSecurityOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterOptions")]
    public IdentityCenterOptionsInput? IdentityCenterOptions { get; init; }

    /// <summary>
    /// List of tags to add to the domain upon creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagList")]
    public IReadOnlyList<Tag>? TagList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneOptions")]
    public AutoTuneOptionsInput? AutoTuneOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffPeakWindowOptions")]
    public OffPeakWindowOptions? OffPeakWindowOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoftwareUpdateOptions")]
    public SoftwareUpdateOptions? SoftwareUpdateOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AIMLOptions")]
    public AimlOptionsInput? AimlOptions { get; init; }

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
    public UseCaseOpensearchDomain202111Request? UseCase { get; init; }

    /// <summary>
    /// The engine mode for the domain. For valid values and requirements, see EngineMode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineMode")]
    public EngineModeOpensearchDomain202111Request? EngineMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchDomain202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && ClusterConfig.ValueEquals(other.ClusterConfig)
            && EbsOptions.ValueEquals(other.EbsOptions)
            && AccessPolicies.ValueEquals(other.AccessPolicies)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && SnapshotOptions.ValueEquals(other.SnapshotOptions)
            && VpcOptions.ValueEquals(other.VpcOptions)
            && CognitoOptions.ValueEquals(other.CognitoOptions)
            && EncryptionAtRestOptions.ValueEquals(other.EncryptionAtRestOptions)
            && NodeToNodeEncryptionOptions.ValueEquals(other.NodeToNodeEncryptionOptions)
            && AdvancedOptions.ValueEquals(other.AdvancedOptions)
            && LogPublishingOptions.ValueEquals(other.LogPublishingOptions)
            && DomainEndpointOptions.ValueEquals(other.DomainEndpointOptions)
            && AdvancedSecurityOptions.ValueEquals(other.AdvancedSecurityOptions)
            && IdentityCenterOptions.ValueEquals(other.IdentityCenterOptions)
            && TagList.ValueEquals(other.TagList)
            && AutoTuneOptions.ValueEquals(other.AutoTuneOptions)
            && OffPeakWindowOptions.ValueEquals(other.OffPeakWindowOptions)
            && SoftwareUpdateOptions.ValueEquals(other.SoftwareUpdateOptions)
            && AimlOptions.ValueEquals(other.AimlOptions)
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
        hash.AddValue(EngineVersion);
        hash.AddValue(ClusterConfig);
        hash.AddValue(EbsOptions);
        hash.AddValue(AccessPolicies);
        hash.AddValue(IpAddressType);
        hash.AddValue(SnapshotOptions);
        hash.AddValue(VpcOptions);
        hash.AddValue(CognitoOptions);
        hash.AddValue(EncryptionAtRestOptions);
        hash.AddValue(NodeToNodeEncryptionOptions);
        hash.AddValue(AdvancedOptions);
        hash.AddValue(LogPublishingOptions);
        hash.AddValue(DomainEndpointOptions);
        hash.AddValue(AdvancedSecurityOptions);
        hash.AddValue(IdentityCenterOptions);
        hash.AddValue(TagList);
        hash.AddValue(AutoTuneOptions);
        hash.AddValue(OffPeakWindowOptions);
        hash.AddValue(SoftwareUpdateOptions);
        hash.AddValue(AimlOptions);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AutomatedSnapshotPauseOptions);
        hash.AddValue(UseCase);
        hash.AddValue(EngineMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// State of the association. Values are ASSOCIATING/ASSOCIATION_FAILED/ACTIVE/DISSOCIATING/DISSOCIATION_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainPackageStatusEsDomainPackageDetails>))]
public sealed class DomainPackageStatusEsDomainPackageDetails : OpenStringEnum<DomainPackageStatusEsDomainPackageDetails>
{
    private DomainPackageStatusEsDomainPackageDetails(string value) : base(value)
    {
    }

    public static readonly DomainPackageStatusEsDomainPackageDetails Associating = new("ASSOCIATING");

    public static readonly DomainPackageStatusEsDomainPackageDetails AssociationFailed = new("ASSOCIATION_FAILED");

    public static readonly DomainPackageStatusEsDomainPackageDetails Active = new("ACTIVE");

    public static readonly DomainPackageStatusEsDomainPackageDetails Dissociating = new("DISSOCIATING");

    public static readonly DomainPackageStatusEsDomainPackageDetails DissociationFailed = new("DISSOCIATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociationFailed,
        Func<TResult> onActive,
        Func<TResult> onDissociating,
        Func<TResult> onDissociationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == AssociationFailed => onAssociationFailed(),
            _ when this == Active => onActive(),
            _ when this == Dissociating => onDissociating(),
            _ when this == DissociationFailed => onDissociationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociationFailed,
        Action onActive,
        Action onDissociating,
        Action onDissociationFailed,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == AssociationFailed) onAssociationFailed();
        else if (this == Active) onActive();
        else if (this == Dissociating) onDissociating();
        else if (this == DissociationFailed) onDissociationFailed();
        else otherwise(Value);
    }
}

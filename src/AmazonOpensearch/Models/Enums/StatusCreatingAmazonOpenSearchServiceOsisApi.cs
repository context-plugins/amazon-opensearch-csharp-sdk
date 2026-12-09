using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the pipeline endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreatingAmazonOpenSearchServiceOsisApi>))]
public sealed class StatusCreatingAmazonOpenSearchServiceOsisApi : OpenStringEnum<StatusCreatingAmazonOpenSearchServiceOsisApi>
{
    private StatusCreatingAmazonOpenSearchServiceOsisApi(string value) : base(value)
    {
    }

    public static readonly StatusCreatingAmazonOpenSearchServiceOsisApi Creating = new("CREATING");

    public static readonly StatusCreatingAmazonOpenSearchServiceOsisApi Active = new("ACTIVE");

    public static readonly StatusCreatingAmazonOpenSearchServiceOsisApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusCreatingAmazonOpenSearchServiceOsisApi Deleting = new("DELETING");

    public static readonly StatusCreatingAmazonOpenSearchServiceOsisApi Revoking = new("REVOKING");

    public static readonly StatusCreatingAmazonOpenSearchServiceOsisApi Revoked = new("REVOKED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onRevoking,
        Func<TResult> onRevoked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Revoking => onRevoking(),
            _ when this == Revoked => onRevoked(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onCreateFailed,
        Action onDeleting,
        Action onRevoking,
        Action onRevoked,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Revoking) onRevoking();
        else if (this == Revoked) onRevoked();
        else otherwise(Value);
    }
}

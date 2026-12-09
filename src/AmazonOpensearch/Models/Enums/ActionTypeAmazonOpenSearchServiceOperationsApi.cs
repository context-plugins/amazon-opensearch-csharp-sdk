using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of action to reschedule. Can be one of SERVICE_SOFTWARE_UPDATE, JVM_HEAP_SIZE_TUNING, or JVM_YOUNG_GEN_TUNING. To retrieve this value, send a ListScheduledActions request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionTypeAmazonOpenSearchServiceOperationsApi>))]
public sealed class ActionTypeAmazonOpenSearchServiceOperationsApi : OpenStringEnum<ActionTypeAmazonOpenSearchServiceOperationsApi>
{
    private ActionTypeAmazonOpenSearchServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionTypeAmazonOpenSearchServiceOperationsApi ServiceSoftwareUpdate = new(
        "SERVICE_SOFTWARE_UPDATE");

    public static readonly ActionTypeAmazonOpenSearchServiceOperationsApi JvmHeapSizeTuning = new(
        "JVM_HEAP_SIZE_TUNING");

    public static readonly ActionTypeAmazonOpenSearchServiceOperationsApi JvmYoungGenTuning = new(
        "JVM_YOUNG_GEN_TUNING");

    public TResult Match<TResult>(Func<TResult> onServiceSoftwareUpdate,
        Func<TResult> onJvmHeapSizeTuning,
        Func<TResult> onJvmYoungGenTuning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceSoftwareUpdate => onServiceSoftwareUpdate(),
            _ when this == JvmHeapSizeTuning => onJvmHeapSizeTuning(),
            _ when this == JvmYoungGenTuning => onJvmYoungGenTuning(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceSoftwareUpdate,
        Action onJvmHeapSizeTuning,
        Action onJvmYoungGenTuning,
        Action<string> otherwise)
    {
        if (this == ServiceSoftwareUpdate) onServiceSoftwareUpdate();
        else if (this == JvmHeapSizeTuning) onJvmHeapSizeTuning();
        else if (this == JvmYoungGenTuning) onJvmYoungGenTuning();
        else otherwise(Value);
    }
}

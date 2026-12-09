using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// When to schedule the action. NOW - Immediately schedules the update to happen in the current hour if there's capacity available. TIMESTAMP - Lets you specify a custom date and time to apply the update. If you specify this value, you must also provide a value for DesiredStartTime. OFF_PEAK_WINDOW - Marks the action to be picked up during an upcoming off-peak window. There's no guarantee that the change will be implemented during the next immediate window. Depending on capacity, it might happen in subsequent days.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduleAtAmazonOpenSearchServiceOperationsApi>))]
public sealed class ScheduleAtAmazonOpenSearchServiceOperationsApi : OpenStringEnum<ScheduleAtAmazonOpenSearchServiceOperationsApi>
{
    private ScheduleAtAmazonOpenSearchServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ScheduleAtAmazonOpenSearchServiceOperationsApi Now = new("NOW");

    public static readonly ScheduleAtAmazonOpenSearchServiceOperationsApi Timestamp = new("TIMESTAMP");

    public static readonly ScheduleAtAmazonOpenSearchServiceOperationsApi OffPeakWindow = new("OFF_PEAK_WINDOW");

    public TResult Match<TResult>(Func<TResult> onNow,
        Func<TResult> onTimestamp,
        Func<TResult> onOffPeakWindow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Now => onNow(),
            _ when this == Timestamp => onTimestamp(),
            _ when this == OffPeakWindow => onOffPeakWindow(),
            _ => otherwise(Value)
        };

    public void Match(Action onNow, Action onTimestamp, Action onOffPeakWindow, Action<string> otherwise)
    {
        if (this == Now) onNow();
        else if (this == Timestamp) onTimestamp();
        else if (this == OffPeakWindow) onOffPeakWindow();
        else otherwise(Value);
    }
}

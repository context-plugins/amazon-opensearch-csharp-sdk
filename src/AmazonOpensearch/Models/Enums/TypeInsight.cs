using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of the insight. Possible values are EVENT and RECOMMENDATION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeInsight>))]
public sealed class TypeInsight : OpenStringEnum<TypeInsight>
{
    private TypeInsight(string value) : base(value)
    {
    }

    public static readonly TypeInsight Event = new("EVENT");

    public static readonly TypeInsight Recommendation = new("RECOMMENDATION");

    public TResult Match<TResult>(Func<TResult> onEvent,
        Func<TResult> onRecommendation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Event => onEvent(),
            _ when this == Recommendation => onRecommendation(),
            _ => otherwise(Value)
        };

    public void Match(Action onEvent, Action onRecommendation, Action<string> otherwise)
    {
        if (this == Event) onEvent();
        else if (this == Recommendation) onRecommendation();
        else otherwise(Value);
    }
}

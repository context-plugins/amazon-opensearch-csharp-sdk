using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of the insight field. Possible values are text and metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeInsightField>))]
public sealed class TypeInsightField : OpenStringEnum<TypeInsightField>
{
    private TypeInsightField(string value) : base(value)
    {
    }

    public static readonly TypeInsightField Text = new("text");

    public static readonly TypeInsightField Metric = new("metric");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onMetric, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Metric => onMetric(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onMetric, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Metric) onMetric();
        else otherwise(Value);
    }
}

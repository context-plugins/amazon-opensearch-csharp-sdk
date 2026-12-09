using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Whether the category was compared successfully. compared means the result is complete; error means the category could not be read.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCategoryDiffResult>))]
public sealed class StatusCategoryDiffResult : OpenStringEnum<StatusCategoryDiffResult>
{
    private StatusCategoryDiffResult(string value) : base(value)
    {
    }

    public static readonly StatusCategoryDiffResult Compared = new("compared");

    public static readonly StatusCategoryDiffResult Error = new("error");

    public TResult Match<TResult>(Func<TResult> onCompared, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compared => onCompared(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompared, Action onError, Action<string> otherwise)
    {
        if (this == Compared) onCompared();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}

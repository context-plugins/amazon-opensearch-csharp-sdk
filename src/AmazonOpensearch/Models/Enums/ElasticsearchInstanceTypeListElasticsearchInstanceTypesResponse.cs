using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse>))]
public sealed class ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse : OpenStringEnum<ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse>
{
    private ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse(string value) : base(value)
    {
    }

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M3MediumElasticsearch = new(
        "m3.medium.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M3LargeElasticsearch = new(
        "m3.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M3XlargeElasticsearch = new(
        "m3.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M32XlargeElasticsearch = new(
        "m3.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M4LargeElasticsearch = new(
        "m4.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M4XlargeElasticsearch = new(
        "m4.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M42XlargeElasticsearch = new(
        "m4.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M44XlargeElasticsearch = new(
        "m4.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M410XlargeElasticsearch = new(
        "m4.10xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M5LargeElasticsearch = new(
        "m5.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M5XlargeElasticsearch = new(
        "m5.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M52XlargeElasticsearch = new(
        "m5.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M54XlargeElasticsearch = new(
        "m5.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse M512XlargeElasticsearch = new(
        "m5.12xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R5LargeElasticsearch = new(
        "r5.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R5XlargeElasticsearch = new(
        "r5.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R52XlargeElasticsearch = new(
        "r5.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R54XlargeElasticsearch = new(
        "r5.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R512XlargeElasticsearch = new(
        "r5.12xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C5LargeElasticsearch = new(
        "c5.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C5XlargeElasticsearch = new(
        "c5.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C52XlargeElasticsearch = new(
        "c5.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C54XlargeElasticsearch = new(
        "c5.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C59XlargeElasticsearch = new(
        "c5.9xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C518XlargeElasticsearch = new(
        "c5.18xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse Ultrawarm1MediumElasticsearch = new(
        "ultrawarm1.medium.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse Ultrawarm1LargeElasticsearch = new(
        "ultrawarm1.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse T2MicroElasticsearch = new(
        "t2.micro.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse T2SmallElasticsearch = new(
        "t2.small.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse T2MediumElasticsearch = new(
        "t2.medium.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R3LargeElasticsearch = new(
        "r3.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R3XlargeElasticsearch = new(
        "r3.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R32XlargeElasticsearch = new(
        "r3.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R34XlargeElasticsearch = new(
        "r3.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R38XlargeElasticsearch = new(
        "r3.8xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I2XlargeElasticsearch = new(
        "i2.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I22XlargeElasticsearch = new(
        "i2.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse D2XlargeElasticsearch = new(
        "d2.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse D22XlargeElasticsearch = new(
        "d2.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse D24XlargeElasticsearch = new(
        "d2.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse D28XlargeElasticsearch = new(
        "d2.8xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C4LargeElasticsearch = new(
        "c4.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C4XlargeElasticsearch = new(
        "c4.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C42XlargeElasticsearch = new(
        "c4.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C44XlargeElasticsearch = new(
        "c4.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse C48XlargeElasticsearch = new(
        "c4.8xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R4LargeElasticsearch = new(
        "r4.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R4XlargeElasticsearch = new(
        "r4.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R42XlargeElasticsearch = new(
        "r4.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R44XlargeElasticsearch = new(
        "r4.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R48XlargeElasticsearch = new(
        "r4.8xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse R416XlargeElasticsearch = new(
        "r4.16xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I3LargeElasticsearch = new(
        "i3.large.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I3XlargeElasticsearch = new(
        "i3.xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I32XlargeElasticsearch = new(
        "i3.2xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I34XlargeElasticsearch = new(
        "i3.4xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I38XlargeElasticsearch = new(
        "i3.8xlarge.elasticsearch");

    public static readonly ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse I316XlargeElasticsearch = new(
        "i3.16xlarge.elasticsearch");

    public TResult Match<TResult>(Func<TResult> onM3MediumElasticsearch,
        Func<TResult> onM3LargeElasticsearch,
        Func<TResult> onM3XlargeElasticsearch,
        Func<TResult> onM32XlargeElasticsearch,
        Func<TResult> onM4LargeElasticsearch,
        Func<TResult> onM4XlargeElasticsearch,
        Func<TResult> onM42XlargeElasticsearch,
        Func<TResult> onM44XlargeElasticsearch,
        Func<TResult> onM410XlargeElasticsearch,
        Func<TResult> onM5LargeElasticsearch,
        Func<TResult> onM5XlargeElasticsearch,
        Func<TResult> onM52XlargeElasticsearch,
        Func<TResult> onM54XlargeElasticsearch,
        Func<TResult> onM512XlargeElasticsearch,
        Func<TResult> onR5LargeElasticsearch,
        Func<TResult> onR5XlargeElasticsearch,
        Func<TResult> onR52XlargeElasticsearch,
        Func<TResult> onR54XlargeElasticsearch,
        Func<TResult> onR512XlargeElasticsearch,
        Func<TResult> onC5LargeElasticsearch,
        Func<TResult> onC5XlargeElasticsearch,
        Func<TResult> onC52XlargeElasticsearch,
        Func<TResult> onC54XlargeElasticsearch,
        Func<TResult> onC59XlargeElasticsearch,
        Func<TResult> onC518XlargeElasticsearch,
        Func<TResult> onUltrawarm1MediumElasticsearch,
        Func<TResult> onUltrawarm1LargeElasticsearch,
        Func<TResult> onT2MicroElasticsearch,
        Func<TResult> onT2SmallElasticsearch,
        Func<TResult> onT2MediumElasticsearch,
        Func<TResult> onR3LargeElasticsearch,
        Func<TResult> onR3XlargeElasticsearch,
        Func<TResult> onR32XlargeElasticsearch,
        Func<TResult> onR34XlargeElasticsearch,
        Func<TResult> onR38XlargeElasticsearch,
        Func<TResult> onI2XlargeElasticsearch,
        Func<TResult> onI22XlargeElasticsearch,
        Func<TResult> onD2XlargeElasticsearch,
        Func<TResult> onD22XlargeElasticsearch,
        Func<TResult> onD24XlargeElasticsearch,
        Func<TResult> onD28XlargeElasticsearch,
        Func<TResult> onC4LargeElasticsearch,
        Func<TResult> onC4XlargeElasticsearch,
        Func<TResult> onC42XlargeElasticsearch,
        Func<TResult> onC44XlargeElasticsearch,
        Func<TResult> onC48XlargeElasticsearch,
        Func<TResult> onR4LargeElasticsearch,
        Func<TResult> onR4XlargeElasticsearch,
        Func<TResult> onR42XlargeElasticsearch,
        Func<TResult> onR44XlargeElasticsearch,
        Func<TResult> onR48XlargeElasticsearch,
        Func<TResult> onR416XlargeElasticsearch,
        Func<TResult> onI3LargeElasticsearch,
        Func<TResult> onI3XlargeElasticsearch,
        Func<TResult> onI32XlargeElasticsearch,
        Func<TResult> onI34XlargeElasticsearch,
        Func<TResult> onI38XlargeElasticsearch,
        Func<TResult> onI316XlargeElasticsearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == M3MediumElasticsearch => onM3MediumElasticsearch(),
            _ when this == M3LargeElasticsearch => onM3LargeElasticsearch(),
            _ when this == M3XlargeElasticsearch => onM3XlargeElasticsearch(),
            _ when this == M32XlargeElasticsearch => onM32XlargeElasticsearch(),
            _ when this == M4LargeElasticsearch => onM4LargeElasticsearch(),
            _ when this == M4XlargeElasticsearch => onM4XlargeElasticsearch(),
            _ when this == M42XlargeElasticsearch => onM42XlargeElasticsearch(),
            _ when this == M44XlargeElasticsearch => onM44XlargeElasticsearch(),
            _ when this == M410XlargeElasticsearch => onM410XlargeElasticsearch(),
            _ when this == M5LargeElasticsearch => onM5LargeElasticsearch(),
            _ when this == M5XlargeElasticsearch => onM5XlargeElasticsearch(),
            _ when this == M52XlargeElasticsearch => onM52XlargeElasticsearch(),
            _ when this == M54XlargeElasticsearch => onM54XlargeElasticsearch(),
            _ when this == M512XlargeElasticsearch => onM512XlargeElasticsearch(),
            _ when this == R5LargeElasticsearch => onR5LargeElasticsearch(),
            _ when this == R5XlargeElasticsearch => onR5XlargeElasticsearch(),
            _ when this == R52XlargeElasticsearch => onR52XlargeElasticsearch(),
            _ when this == R54XlargeElasticsearch => onR54XlargeElasticsearch(),
            _ when this == R512XlargeElasticsearch => onR512XlargeElasticsearch(),
            _ when this == C5LargeElasticsearch => onC5LargeElasticsearch(),
            _ when this == C5XlargeElasticsearch => onC5XlargeElasticsearch(),
            _ when this == C52XlargeElasticsearch => onC52XlargeElasticsearch(),
            _ when this == C54XlargeElasticsearch => onC54XlargeElasticsearch(),
            _ when this == C59XlargeElasticsearch => onC59XlargeElasticsearch(),
            _ when this == C518XlargeElasticsearch => onC518XlargeElasticsearch(),
            _ when this == Ultrawarm1MediumElasticsearch => onUltrawarm1MediumElasticsearch(),
            _ when this == Ultrawarm1LargeElasticsearch => onUltrawarm1LargeElasticsearch(),
            _ when this == T2MicroElasticsearch => onT2MicroElasticsearch(),
            _ when this == T2SmallElasticsearch => onT2SmallElasticsearch(),
            _ when this == T2MediumElasticsearch => onT2MediumElasticsearch(),
            _ when this == R3LargeElasticsearch => onR3LargeElasticsearch(),
            _ when this == R3XlargeElasticsearch => onR3XlargeElasticsearch(),
            _ when this == R32XlargeElasticsearch => onR32XlargeElasticsearch(),
            _ when this == R34XlargeElasticsearch => onR34XlargeElasticsearch(),
            _ when this == R38XlargeElasticsearch => onR38XlargeElasticsearch(),
            _ when this == I2XlargeElasticsearch => onI2XlargeElasticsearch(),
            _ when this == I22XlargeElasticsearch => onI22XlargeElasticsearch(),
            _ when this == D2XlargeElasticsearch => onD2XlargeElasticsearch(),
            _ when this == D22XlargeElasticsearch => onD22XlargeElasticsearch(),
            _ when this == D24XlargeElasticsearch => onD24XlargeElasticsearch(),
            _ when this == D28XlargeElasticsearch => onD28XlargeElasticsearch(),
            _ when this == C4LargeElasticsearch => onC4LargeElasticsearch(),
            _ when this == C4XlargeElasticsearch => onC4XlargeElasticsearch(),
            _ when this == C42XlargeElasticsearch => onC42XlargeElasticsearch(),
            _ when this == C44XlargeElasticsearch => onC44XlargeElasticsearch(),
            _ when this == C48XlargeElasticsearch => onC48XlargeElasticsearch(),
            _ when this == R4LargeElasticsearch => onR4LargeElasticsearch(),
            _ when this == R4XlargeElasticsearch => onR4XlargeElasticsearch(),
            _ when this == R42XlargeElasticsearch => onR42XlargeElasticsearch(),
            _ when this == R44XlargeElasticsearch => onR44XlargeElasticsearch(),
            _ when this == R48XlargeElasticsearch => onR48XlargeElasticsearch(),
            _ when this == R416XlargeElasticsearch => onR416XlargeElasticsearch(),
            _ when this == I3LargeElasticsearch => onI3LargeElasticsearch(),
            _ when this == I3XlargeElasticsearch => onI3XlargeElasticsearch(),
            _ when this == I32XlargeElasticsearch => onI32XlargeElasticsearch(),
            _ when this == I34XlargeElasticsearch => onI34XlargeElasticsearch(),
            _ when this == I38XlargeElasticsearch => onI38XlargeElasticsearch(),
            _ when this == I316XlargeElasticsearch => onI316XlargeElasticsearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onM3MediumElasticsearch,
        Action onM3LargeElasticsearch,
        Action onM3XlargeElasticsearch,
        Action onM32XlargeElasticsearch,
        Action onM4LargeElasticsearch,
        Action onM4XlargeElasticsearch,
        Action onM42XlargeElasticsearch,
        Action onM44XlargeElasticsearch,
        Action onM410XlargeElasticsearch,
        Action onM5LargeElasticsearch,
        Action onM5XlargeElasticsearch,
        Action onM52XlargeElasticsearch,
        Action onM54XlargeElasticsearch,
        Action onM512XlargeElasticsearch,
        Action onR5LargeElasticsearch,
        Action onR5XlargeElasticsearch,
        Action onR52XlargeElasticsearch,
        Action onR54XlargeElasticsearch,
        Action onR512XlargeElasticsearch,
        Action onC5LargeElasticsearch,
        Action onC5XlargeElasticsearch,
        Action onC52XlargeElasticsearch,
        Action onC54XlargeElasticsearch,
        Action onC59XlargeElasticsearch,
        Action onC518XlargeElasticsearch,
        Action onUltrawarm1MediumElasticsearch,
        Action onUltrawarm1LargeElasticsearch,
        Action onT2MicroElasticsearch,
        Action onT2SmallElasticsearch,
        Action onT2MediumElasticsearch,
        Action onR3LargeElasticsearch,
        Action onR3XlargeElasticsearch,
        Action onR32XlargeElasticsearch,
        Action onR34XlargeElasticsearch,
        Action onR38XlargeElasticsearch,
        Action onI2XlargeElasticsearch,
        Action onI22XlargeElasticsearch,
        Action onD2XlargeElasticsearch,
        Action onD22XlargeElasticsearch,
        Action onD24XlargeElasticsearch,
        Action onD28XlargeElasticsearch,
        Action onC4LargeElasticsearch,
        Action onC4XlargeElasticsearch,
        Action onC42XlargeElasticsearch,
        Action onC44XlargeElasticsearch,
        Action onC48XlargeElasticsearch,
        Action onR4LargeElasticsearch,
        Action onR4XlargeElasticsearch,
        Action onR42XlargeElasticsearch,
        Action onR44XlargeElasticsearch,
        Action onR48XlargeElasticsearch,
        Action onR416XlargeElasticsearch,
        Action onI3LargeElasticsearch,
        Action onI3XlargeElasticsearch,
        Action onI32XlargeElasticsearch,
        Action onI34XlargeElasticsearch,
        Action onI38XlargeElasticsearch,
        Action onI316XlargeElasticsearch,
        Action<string> otherwise)
    {
        if (this == M3MediumElasticsearch) onM3MediumElasticsearch();
        else if (this == M3LargeElasticsearch) onM3LargeElasticsearch();
        else if (this == M3XlargeElasticsearch) onM3XlargeElasticsearch();
        else if (this == M32XlargeElasticsearch) onM32XlargeElasticsearch();
        else if (this == M4LargeElasticsearch) onM4LargeElasticsearch();
        else if (this == M4XlargeElasticsearch) onM4XlargeElasticsearch();
        else if (this == M42XlargeElasticsearch) onM42XlargeElasticsearch();
        else if (this == M44XlargeElasticsearch) onM44XlargeElasticsearch();
        else if (this == M410XlargeElasticsearch) onM410XlargeElasticsearch();
        else if (this == M5LargeElasticsearch) onM5LargeElasticsearch();
        else if (this == M5XlargeElasticsearch) onM5XlargeElasticsearch();
        else if (this == M52XlargeElasticsearch) onM52XlargeElasticsearch();
        else if (this == M54XlargeElasticsearch) onM54XlargeElasticsearch();
        else if (this == M512XlargeElasticsearch) onM512XlargeElasticsearch();
        else if (this == R5LargeElasticsearch) onR5LargeElasticsearch();
        else if (this == R5XlargeElasticsearch) onR5XlargeElasticsearch();
        else if (this == R52XlargeElasticsearch) onR52XlargeElasticsearch();
        else if (this == R54XlargeElasticsearch) onR54XlargeElasticsearch();
        else if (this == R512XlargeElasticsearch) onR512XlargeElasticsearch();
        else if (this == C5LargeElasticsearch) onC5LargeElasticsearch();
        else if (this == C5XlargeElasticsearch) onC5XlargeElasticsearch();
        else if (this == C52XlargeElasticsearch) onC52XlargeElasticsearch();
        else if (this == C54XlargeElasticsearch) onC54XlargeElasticsearch();
        else if (this == C59XlargeElasticsearch) onC59XlargeElasticsearch();
        else if (this == C518XlargeElasticsearch) onC518XlargeElasticsearch();
        else if (this == Ultrawarm1MediumElasticsearch) onUltrawarm1MediumElasticsearch();
        else if (this == Ultrawarm1LargeElasticsearch) onUltrawarm1LargeElasticsearch();
        else if (this == T2MicroElasticsearch) onT2MicroElasticsearch();
        else if (this == T2SmallElasticsearch) onT2SmallElasticsearch();
        else if (this == T2MediumElasticsearch) onT2MediumElasticsearch();
        else if (this == R3LargeElasticsearch) onR3LargeElasticsearch();
        else if (this == R3XlargeElasticsearch) onR3XlargeElasticsearch();
        else if (this == R32XlargeElasticsearch) onR32XlargeElasticsearch();
        else if (this == R34XlargeElasticsearch) onR34XlargeElasticsearch();
        else if (this == R38XlargeElasticsearch) onR38XlargeElasticsearch();
        else if (this == I2XlargeElasticsearch) onI2XlargeElasticsearch();
        else if (this == I22XlargeElasticsearch) onI22XlargeElasticsearch();
        else if (this == D2XlargeElasticsearch) onD2XlargeElasticsearch();
        else if (this == D22XlargeElasticsearch) onD22XlargeElasticsearch();
        else if (this == D24XlargeElasticsearch) onD24XlargeElasticsearch();
        else if (this == D28XlargeElasticsearch) onD28XlargeElasticsearch();
        else if (this == C4LargeElasticsearch) onC4LargeElasticsearch();
        else if (this == C4XlargeElasticsearch) onC4XlargeElasticsearch();
        else if (this == C42XlargeElasticsearch) onC42XlargeElasticsearch();
        else if (this == C44XlargeElasticsearch) onC44XlargeElasticsearch();
        else if (this == C48XlargeElasticsearch) onC48XlargeElasticsearch();
        else if (this == R4LargeElasticsearch) onR4LargeElasticsearch();
        else if (this == R4XlargeElasticsearch) onR4XlargeElasticsearch();
        else if (this == R42XlargeElasticsearch) onR42XlargeElasticsearch();
        else if (this == R44XlargeElasticsearch) onR44XlargeElasticsearch();
        else if (this == R48XlargeElasticsearch) onR48XlargeElasticsearch();
        else if (this == R416XlargeElasticsearch) onR416XlargeElasticsearch();
        else if (this == I3LargeElasticsearch) onI3LargeElasticsearch();
        else if (this == I3XlargeElasticsearch) onI3XlargeElasticsearch();
        else if (this == I32XlargeElasticsearch) onI32XlargeElasticsearch();
        else if (this == I34XlargeElasticsearch) onI34XlargeElasticsearch();
        else if (this == I38XlargeElasticsearch) onI38XlargeElasticsearch();
        else if (this == I316XlargeElasticsearch) onI316XlargeElasticsearch();
        else otherwise(Value);
    }
}

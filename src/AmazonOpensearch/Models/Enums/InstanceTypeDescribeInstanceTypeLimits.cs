using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceTypeDescribeInstanceTypeLimits>))]
public sealed class InstanceTypeDescribeInstanceTypeLimits : OpenStringEnum<InstanceTypeDescribeInstanceTypeLimits>
{
    private InstanceTypeDescribeInstanceTypeLimits(string value) : base(value)
    {
    }

    public static readonly InstanceTypeDescribeInstanceTypeLimits M3MediumSearch = new("m3.medium.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M3LargeSearch = new("m3.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M3XlargeSearch = new("m3.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M32XlargeSearch = new("m3.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M4LargeSearch = new("m4.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M4XlargeSearch = new("m4.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M42XlargeSearch = new("m4.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M44XlargeSearch = new("m4.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M410XlargeSearch = new("m4.10xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M5LargeSearch = new("m5.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M5XlargeSearch = new("m5.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M52XlargeSearch = new("m5.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M54XlargeSearch = new("m5.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M512XlargeSearch = new("m5.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M524XlargeSearch = new("m5.24xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R5LargeSearch = new("r5.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R5XlargeSearch = new("r5.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R52XlargeSearch = new("r5.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R54XlargeSearch = new("r5.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R512XlargeSearch = new("r5.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R524XlargeSearch = new("r5.24xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C5LargeSearch = new("c5.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C5XlargeSearch = new("c5.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C52XlargeSearch = new("c5.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C54XlargeSearch = new("c5.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C59XlargeSearch = new("c5.9xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C518XlargeSearch = new("c5.18xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T3NanoSearch = new("t3.nano.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T3MicroSearch = new("t3.micro.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T3SmallSearch = new("t3.small.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T3MediumSearch = new("t3.medium.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T3LargeSearch = new("t3.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T3XlargeSearch = new("t3.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T32XlargeSearch = new("t3.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or1MediumSearch = new("or1.medium.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or1LargeSearch = new("or1.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or1XlargeSearch = new("or1.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or12XlargeSearch = new("or1.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or14XlargeSearch = new("or1.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or18XlargeSearch = new("or1.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or112XlargeSearch = new("or1.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Or116XlargeSearch = new("or1.16xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Ultrawarm1MediumSearch = new(
        "ultrawarm1.medium.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Ultrawarm1LargeSearch = new(
        "ultrawarm1.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits Ultrawarm1XlargeSearch = new(
        "ultrawarm1.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T2MicroSearch = new("t2.micro.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T2SmallSearch = new("t2.small.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T2MediumSearch = new("t2.medium.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R3LargeSearch = new("r3.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R3XlargeSearch = new("r3.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R32XlargeSearch = new("r3.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R34XlargeSearch = new("r3.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R38XlargeSearch = new("r3.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I2XlargeSearch = new("i2.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I22XlargeSearch = new("i2.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits D2XlargeSearch = new("d2.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits D22XlargeSearch = new("d2.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits D24XlargeSearch = new("d2.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits D28XlargeSearch = new("d2.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C4LargeSearch = new("c4.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C4XlargeSearch = new("c4.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C42XlargeSearch = new("c4.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C44XlargeSearch = new("c4.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C48XlargeSearch = new("c4.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R4LargeSearch = new("r4.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R4XlargeSearch = new("r4.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R42XlargeSearch = new("r4.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R44XlargeSearch = new("r4.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R48XlargeSearch = new("r4.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R416XlargeSearch = new("r4.16xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I3LargeSearch = new("i3.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I3XlargeSearch = new("i3.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I32XlargeSearch = new("i3.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I34XlargeSearch = new("i3.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I38XlargeSearch = new("i3.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits I316XlargeSearch = new("i3.16xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6GLargeSearch = new("r6g.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6GXlargeSearch = new("r6g.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6G2XlargeSearch = new("r6g.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6G4XlargeSearch = new("r6g.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6G8XlargeSearch = new("r6g.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6G12XlargeSearch = new("r6g.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M6GLargeSearch = new("m6g.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M6GXlargeSearch = new("m6g.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M6G2XlargeSearch = new("m6g.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M6G4XlargeSearch = new("m6g.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M6G8XlargeSearch = new("m6g.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits M6G12XlargeSearch = new("m6g.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C6GLargeSearch = new("c6g.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C6GXlargeSearch = new("c6g.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C6G2XlargeSearch = new("c6g.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C6G4XlargeSearch = new("c6g.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C6G8XlargeSearch = new("c6g.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits C6G12XlargeSearch = new("c6g.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6GdLargeSearch = new("r6gd.large.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6GdXlargeSearch = new("r6gd.xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6Gd2XlargeSearch = new("r6gd.2xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6Gd4XlargeSearch = new("r6gd.4xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6Gd8XlargeSearch = new("r6gd.8xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6Gd12XlargeSearch = new("r6gd.12xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits R6Gd16XlargeSearch = new("r6gd.16xlarge.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T4GSmallSearch = new("t4g.small.search");

    public static readonly InstanceTypeDescribeInstanceTypeLimits T4GMediumSearch = new("t4g.medium.search");

    public TResult Match<TResult>(Func<TResult> onM3MediumSearch,
        Func<TResult> onM3LargeSearch,
        Func<TResult> onM3XlargeSearch,
        Func<TResult> onM32XlargeSearch,
        Func<TResult> onM4LargeSearch,
        Func<TResult> onM4XlargeSearch,
        Func<TResult> onM42XlargeSearch,
        Func<TResult> onM44XlargeSearch,
        Func<TResult> onM410XlargeSearch,
        Func<TResult> onM5LargeSearch,
        Func<TResult> onM5XlargeSearch,
        Func<TResult> onM52XlargeSearch,
        Func<TResult> onM54XlargeSearch,
        Func<TResult> onM512XlargeSearch,
        Func<TResult> onM524XlargeSearch,
        Func<TResult> onR5LargeSearch,
        Func<TResult> onR5XlargeSearch,
        Func<TResult> onR52XlargeSearch,
        Func<TResult> onR54XlargeSearch,
        Func<TResult> onR512XlargeSearch,
        Func<TResult> onR524XlargeSearch,
        Func<TResult> onC5LargeSearch,
        Func<TResult> onC5XlargeSearch,
        Func<TResult> onC52XlargeSearch,
        Func<TResult> onC54XlargeSearch,
        Func<TResult> onC59XlargeSearch,
        Func<TResult> onC518XlargeSearch,
        Func<TResult> onT3NanoSearch,
        Func<TResult> onT3MicroSearch,
        Func<TResult> onT3SmallSearch,
        Func<TResult> onT3MediumSearch,
        Func<TResult> onT3LargeSearch,
        Func<TResult> onT3XlargeSearch,
        Func<TResult> onT32XlargeSearch,
        Func<TResult> onOr1MediumSearch,
        Func<TResult> onOr1LargeSearch,
        Func<TResult> onOr1XlargeSearch,
        Func<TResult> onOr12XlargeSearch,
        Func<TResult> onOr14XlargeSearch,
        Func<TResult> onOr18XlargeSearch,
        Func<TResult> onOr112XlargeSearch,
        Func<TResult> onOr116XlargeSearch,
        Func<TResult> onUltrawarm1MediumSearch,
        Func<TResult> onUltrawarm1LargeSearch,
        Func<TResult> onUltrawarm1XlargeSearch,
        Func<TResult> onT2MicroSearch,
        Func<TResult> onT2SmallSearch,
        Func<TResult> onT2MediumSearch,
        Func<TResult> onR3LargeSearch,
        Func<TResult> onR3XlargeSearch,
        Func<TResult> onR32XlargeSearch,
        Func<TResult> onR34XlargeSearch,
        Func<TResult> onR38XlargeSearch,
        Func<TResult> onI2XlargeSearch,
        Func<TResult> onI22XlargeSearch,
        Func<TResult> onD2XlargeSearch,
        Func<TResult> onD22XlargeSearch,
        Func<TResult> onD24XlargeSearch,
        Func<TResult> onD28XlargeSearch,
        Func<TResult> onC4LargeSearch,
        Func<TResult> onC4XlargeSearch,
        Func<TResult> onC42XlargeSearch,
        Func<TResult> onC44XlargeSearch,
        Func<TResult> onC48XlargeSearch,
        Func<TResult> onR4LargeSearch,
        Func<TResult> onR4XlargeSearch,
        Func<TResult> onR42XlargeSearch,
        Func<TResult> onR44XlargeSearch,
        Func<TResult> onR48XlargeSearch,
        Func<TResult> onR416XlargeSearch,
        Func<TResult> onI3LargeSearch,
        Func<TResult> onI3XlargeSearch,
        Func<TResult> onI32XlargeSearch,
        Func<TResult> onI34XlargeSearch,
        Func<TResult> onI38XlargeSearch,
        Func<TResult> onI316XlargeSearch,
        Func<TResult> onR6GLargeSearch,
        Func<TResult> onR6GXlargeSearch,
        Func<TResult> onR6G2XlargeSearch,
        Func<TResult> onR6G4XlargeSearch,
        Func<TResult> onR6G8XlargeSearch,
        Func<TResult> onR6G12XlargeSearch,
        Func<TResult> onM6GLargeSearch,
        Func<TResult> onM6GXlargeSearch,
        Func<TResult> onM6G2XlargeSearch,
        Func<TResult> onM6G4XlargeSearch,
        Func<TResult> onM6G8XlargeSearch,
        Func<TResult> onM6G12XlargeSearch,
        Func<TResult> onC6GLargeSearch,
        Func<TResult> onC6GXlargeSearch,
        Func<TResult> onC6G2XlargeSearch,
        Func<TResult> onC6G4XlargeSearch,
        Func<TResult> onC6G8XlargeSearch,
        Func<TResult> onC6G12XlargeSearch,
        Func<TResult> onR6GdLargeSearch,
        Func<TResult> onR6GdXlargeSearch,
        Func<TResult> onR6Gd2XlargeSearch,
        Func<TResult> onR6Gd4XlargeSearch,
        Func<TResult> onR6Gd8XlargeSearch,
        Func<TResult> onR6Gd12XlargeSearch,
        Func<TResult> onR6Gd16XlargeSearch,
        Func<TResult> onT4GSmallSearch,
        Func<TResult> onT4GMediumSearch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == M3MediumSearch => onM3MediumSearch(),
            _ when this == M3LargeSearch => onM3LargeSearch(),
            _ when this == M3XlargeSearch => onM3XlargeSearch(),
            _ when this == M32XlargeSearch => onM32XlargeSearch(),
            _ when this == M4LargeSearch => onM4LargeSearch(),
            _ when this == M4XlargeSearch => onM4XlargeSearch(),
            _ when this == M42XlargeSearch => onM42XlargeSearch(),
            _ when this == M44XlargeSearch => onM44XlargeSearch(),
            _ when this == M410XlargeSearch => onM410XlargeSearch(),
            _ when this == M5LargeSearch => onM5LargeSearch(),
            _ when this == M5XlargeSearch => onM5XlargeSearch(),
            _ when this == M52XlargeSearch => onM52XlargeSearch(),
            _ when this == M54XlargeSearch => onM54XlargeSearch(),
            _ when this == M512XlargeSearch => onM512XlargeSearch(),
            _ when this == M524XlargeSearch => onM524XlargeSearch(),
            _ when this == R5LargeSearch => onR5LargeSearch(),
            _ when this == R5XlargeSearch => onR5XlargeSearch(),
            _ when this == R52XlargeSearch => onR52XlargeSearch(),
            _ when this == R54XlargeSearch => onR54XlargeSearch(),
            _ when this == R512XlargeSearch => onR512XlargeSearch(),
            _ when this == R524XlargeSearch => onR524XlargeSearch(),
            _ when this == C5LargeSearch => onC5LargeSearch(),
            _ when this == C5XlargeSearch => onC5XlargeSearch(),
            _ when this == C52XlargeSearch => onC52XlargeSearch(),
            _ when this == C54XlargeSearch => onC54XlargeSearch(),
            _ when this == C59XlargeSearch => onC59XlargeSearch(),
            _ when this == C518XlargeSearch => onC518XlargeSearch(),
            _ when this == T3NanoSearch => onT3NanoSearch(),
            _ when this == T3MicroSearch => onT3MicroSearch(),
            _ when this == T3SmallSearch => onT3SmallSearch(),
            _ when this == T3MediumSearch => onT3MediumSearch(),
            _ when this == T3LargeSearch => onT3LargeSearch(),
            _ when this == T3XlargeSearch => onT3XlargeSearch(),
            _ when this == T32XlargeSearch => onT32XlargeSearch(),
            _ when this == Or1MediumSearch => onOr1MediumSearch(),
            _ when this == Or1LargeSearch => onOr1LargeSearch(),
            _ when this == Or1XlargeSearch => onOr1XlargeSearch(),
            _ when this == Or12XlargeSearch => onOr12XlargeSearch(),
            _ when this == Or14XlargeSearch => onOr14XlargeSearch(),
            _ when this == Or18XlargeSearch => onOr18XlargeSearch(),
            _ when this == Or112XlargeSearch => onOr112XlargeSearch(),
            _ when this == Or116XlargeSearch => onOr116XlargeSearch(),
            _ when this == Ultrawarm1MediumSearch => onUltrawarm1MediumSearch(),
            _ when this == Ultrawarm1LargeSearch => onUltrawarm1LargeSearch(),
            _ when this == Ultrawarm1XlargeSearch => onUltrawarm1XlargeSearch(),
            _ when this == T2MicroSearch => onT2MicroSearch(),
            _ when this == T2SmallSearch => onT2SmallSearch(),
            _ when this == T2MediumSearch => onT2MediumSearch(),
            _ when this == R3LargeSearch => onR3LargeSearch(),
            _ when this == R3XlargeSearch => onR3XlargeSearch(),
            _ when this == R32XlargeSearch => onR32XlargeSearch(),
            _ when this == R34XlargeSearch => onR34XlargeSearch(),
            _ when this == R38XlargeSearch => onR38XlargeSearch(),
            _ when this == I2XlargeSearch => onI2XlargeSearch(),
            _ when this == I22XlargeSearch => onI22XlargeSearch(),
            _ when this == D2XlargeSearch => onD2XlargeSearch(),
            _ when this == D22XlargeSearch => onD22XlargeSearch(),
            _ when this == D24XlargeSearch => onD24XlargeSearch(),
            _ when this == D28XlargeSearch => onD28XlargeSearch(),
            _ when this == C4LargeSearch => onC4LargeSearch(),
            _ when this == C4XlargeSearch => onC4XlargeSearch(),
            _ when this == C42XlargeSearch => onC42XlargeSearch(),
            _ when this == C44XlargeSearch => onC44XlargeSearch(),
            _ when this == C48XlargeSearch => onC48XlargeSearch(),
            _ when this == R4LargeSearch => onR4LargeSearch(),
            _ when this == R4XlargeSearch => onR4XlargeSearch(),
            _ when this == R42XlargeSearch => onR42XlargeSearch(),
            _ when this == R44XlargeSearch => onR44XlargeSearch(),
            _ when this == R48XlargeSearch => onR48XlargeSearch(),
            _ when this == R416XlargeSearch => onR416XlargeSearch(),
            _ when this == I3LargeSearch => onI3LargeSearch(),
            _ when this == I3XlargeSearch => onI3XlargeSearch(),
            _ when this == I32XlargeSearch => onI32XlargeSearch(),
            _ when this == I34XlargeSearch => onI34XlargeSearch(),
            _ when this == I38XlargeSearch => onI38XlargeSearch(),
            _ when this == I316XlargeSearch => onI316XlargeSearch(),
            _ when this == R6GLargeSearch => onR6GLargeSearch(),
            _ when this == R6GXlargeSearch => onR6GXlargeSearch(),
            _ when this == R6G2XlargeSearch => onR6G2XlargeSearch(),
            _ when this == R6G4XlargeSearch => onR6G4XlargeSearch(),
            _ when this == R6G8XlargeSearch => onR6G8XlargeSearch(),
            _ when this == R6G12XlargeSearch => onR6G12XlargeSearch(),
            _ when this == M6GLargeSearch => onM6GLargeSearch(),
            _ when this == M6GXlargeSearch => onM6GXlargeSearch(),
            _ when this == M6G2XlargeSearch => onM6G2XlargeSearch(),
            _ when this == M6G4XlargeSearch => onM6G4XlargeSearch(),
            _ when this == M6G8XlargeSearch => onM6G8XlargeSearch(),
            _ when this == M6G12XlargeSearch => onM6G12XlargeSearch(),
            _ when this == C6GLargeSearch => onC6GLargeSearch(),
            _ when this == C6GXlargeSearch => onC6GXlargeSearch(),
            _ when this == C6G2XlargeSearch => onC6G2XlargeSearch(),
            _ when this == C6G4XlargeSearch => onC6G4XlargeSearch(),
            _ when this == C6G8XlargeSearch => onC6G8XlargeSearch(),
            _ when this == C6G12XlargeSearch => onC6G12XlargeSearch(),
            _ when this == R6GdLargeSearch => onR6GdLargeSearch(),
            _ when this == R6GdXlargeSearch => onR6GdXlargeSearch(),
            _ when this == R6Gd2XlargeSearch => onR6Gd2XlargeSearch(),
            _ when this == R6Gd4XlargeSearch => onR6Gd4XlargeSearch(),
            _ when this == R6Gd8XlargeSearch => onR6Gd8XlargeSearch(),
            _ when this == R6Gd12XlargeSearch => onR6Gd12XlargeSearch(),
            _ when this == R6Gd16XlargeSearch => onR6Gd16XlargeSearch(),
            _ when this == T4GSmallSearch => onT4GSmallSearch(),
            _ when this == T4GMediumSearch => onT4GMediumSearch(),
            _ => otherwise(Value)
        };

    public void Match(Action onM3MediumSearch,
        Action onM3LargeSearch,
        Action onM3XlargeSearch,
        Action onM32XlargeSearch,
        Action onM4LargeSearch,
        Action onM4XlargeSearch,
        Action onM42XlargeSearch,
        Action onM44XlargeSearch,
        Action onM410XlargeSearch,
        Action onM5LargeSearch,
        Action onM5XlargeSearch,
        Action onM52XlargeSearch,
        Action onM54XlargeSearch,
        Action onM512XlargeSearch,
        Action onM524XlargeSearch,
        Action onR5LargeSearch,
        Action onR5XlargeSearch,
        Action onR52XlargeSearch,
        Action onR54XlargeSearch,
        Action onR512XlargeSearch,
        Action onR524XlargeSearch,
        Action onC5LargeSearch,
        Action onC5XlargeSearch,
        Action onC52XlargeSearch,
        Action onC54XlargeSearch,
        Action onC59XlargeSearch,
        Action onC518XlargeSearch,
        Action onT3NanoSearch,
        Action onT3MicroSearch,
        Action onT3SmallSearch,
        Action onT3MediumSearch,
        Action onT3LargeSearch,
        Action onT3XlargeSearch,
        Action onT32XlargeSearch,
        Action onOr1MediumSearch,
        Action onOr1LargeSearch,
        Action onOr1XlargeSearch,
        Action onOr12XlargeSearch,
        Action onOr14XlargeSearch,
        Action onOr18XlargeSearch,
        Action onOr112XlargeSearch,
        Action onOr116XlargeSearch,
        Action onUltrawarm1MediumSearch,
        Action onUltrawarm1LargeSearch,
        Action onUltrawarm1XlargeSearch,
        Action onT2MicroSearch,
        Action onT2SmallSearch,
        Action onT2MediumSearch,
        Action onR3LargeSearch,
        Action onR3XlargeSearch,
        Action onR32XlargeSearch,
        Action onR34XlargeSearch,
        Action onR38XlargeSearch,
        Action onI2XlargeSearch,
        Action onI22XlargeSearch,
        Action onD2XlargeSearch,
        Action onD22XlargeSearch,
        Action onD24XlargeSearch,
        Action onD28XlargeSearch,
        Action onC4LargeSearch,
        Action onC4XlargeSearch,
        Action onC42XlargeSearch,
        Action onC44XlargeSearch,
        Action onC48XlargeSearch,
        Action onR4LargeSearch,
        Action onR4XlargeSearch,
        Action onR42XlargeSearch,
        Action onR44XlargeSearch,
        Action onR48XlargeSearch,
        Action onR416XlargeSearch,
        Action onI3LargeSearch,
        Action onI3XlargeSearch,
        Action onI32XlargeSearch,
        Action onI34XlargeSearch,
        Action onI38XlargeSearch,
        Action onI316XlargeSearch,
        Action onR6GLargeSearch,
        Action onR6GXlargeSearch,
        Action onR6G2XlargeSearch,
        Action onR6G4XlargeSearch,
        Action onR6G8XlargeSearch,
        Action onR6G12XlargeSearch,
        Action onM6GLargeSearch,
        Action onM6GXlargeSearch,
        Action onM6G2XlargeSearch,
        Action onM6G4XlargeSearch,
        Action onM6G8XlargeSearch,
        Action onM6G12XlargeSearch,
        Action onC6GLargeSearch,
        Action onC6GXlargeSearch,
        Action onC6G2XlargeSearch,
        Action onC6G4XlargeSearch,
        Action onC6G8XlargeSearch,
        Action onC6G12XlargeSearch,
        Action onR6GdLargeSearch,
        Action onR6GdXlargeSearch,
        Action onR6Gd2XlargeSearch,
        Action onR6Gd4XlargeSearch,
        Action onR6Gd8XlargeSearch,
        Action onR6Gd12XlargeSearch,
        Action onR6Gd16XlargeSearch,
        Action onT4GSmallSearch,
        Action onT4GMediumSearch,
        Action<string> otherwise)
    {
        if (this == M3MediumSearch) onM3MediumSearch();
        else if (this == M3LargeSearch) onM3LargeSearch();
        else if (this == M3XlargeSearch) onM3XlargeSearch();
        else if (this == M32XlargeSearch) onM32XlargeSearch();
        else if (this == M4LargeSearch) onM4LargeSearch();
        else if (this == M4XlargeSearch) onM4XlargeSearch();
        else if (this == M42XlargeSearch) onM42XlargeSearch();
        else if (this == M44XlargeSearch) onM44XlargeSearch();
        else if (this == M410XlargeSearch) onM410XlargeSearch();
        else if (this == M5LargeSearch) onM5LargeSearch();
        else if (this == M5XlargeSearch) onM5XlargeSearch();
        else if (this == M52XlargeSearch) onM52XlargeSearch();
        else if (this == M54XlargeSearch) onM54XlargeSearch();
        else if (this == M512XlargeSearch) onM512XlargeSearch();
        else if (this == M524XlargeSearch) onM524XlargeSearch();
        else if (this == R5LargeSearch) onR5LargeSearch();
        else if (this == R5XlargeSearch) onR5XlargeSearch();
        else if (this == R52XlargeSearch) onR52XlargeSearch();
        else if (this == R54XlargeSearch) onR54XlargeSearch();
        else if (this == R512XlargeSearch) onR512XlargeSearch();
        else if (this == R524XlargeSearch) onR524XlargeSearch();
        else if (this == C5LargeSearch) onC5LargeSearch();
        else if (this == C5XlargeSearch) onC5XlargeSearch();
        else if (this == C52XlargeSearch) onC52XlargeSearch();
        else if (this == C54XlargeSearch) onC54XlargeSearch();
        else if (this == C59XlargeSearch) onC59XlargeSearch();
        else if (this == C518XlargeSearch) onC518XlargeSearch();
        else if (this == T3NanoSearch) onT3NanoSearch();
        else if (this == T3MicroSearch) onT3MicroSearch();
        else if (this == T3SmallSearch) onT3SmallSearch();
        else if (this == T3MediumSearch) onT3MediumSearch();
        else if (this == T3LargeSearch) onT3LargeSearch();
        else if (this == T3XlargeSearch) onT3XlargeSearch();
        else if (this == T32XlargeSearch) onT32XlargeSearch();
        else if (this == Or1MediumSearch) onOr1MediumSearch();
        else if (this == Or1LargeSearch) onOr1LargeSearch();
        else if (this == Or1XlargeSearch) onOr1XlargeSearch();
        else if (this == Or12XlargeSearch) onOr12XlargeSearch();
        else if (this == Or14XlargeSearch) onOr14XlargeSearch();
        else if (this == Or18XlargeSearch) onOr18XlargeSearch();
        else if (this == Or112XlargeSearch) onOr112XlargeSearch();
        else if (this == Or116XlargeSearch) onOr116XlargeSearch();
        else if (this == Ultrawarm1MediumSearch) onUltrawarm1MediumSearch();
        else if (this == Ultrawarm1LargeSearch) onUltrawarm1LargeSearch();
        else if (this == Ultrawarm1XlargeSearch) onUltrawarm1XlargeSearch();
        else if (this == T2MicroSearch) onT2MicroSearch();
        else if (this == T2SmallSearch) onT2SmallSearch();
        else if (this == T2MediumSearch) onT2MediumSearch();
        else if (this == R3LargeSearch) onR3LargeSearch();
        else if (this == R3XlargeSearch) onR3XlargeSearch();
        else if (this == R32XlargeSearch) onR32XlargeSearch();
        else if (this == R34XlargeSearch) onR34XlargeSearch();
        else if (this == R38XlargeSearch) onR38XlargeSearch();
        else if (this == I2XlargeSearch) onI2XlargeSearch();
        else if (this == I22XlargeSearch) onI22XlargeSearch();
        else if (this == D2XlargeSearch) onD2XlargeSearch();
        else if (this == D22XlargeSearch) onD22XlargeSearch();
        else if (this == D24XlargeSearch) onD24XlargeSearch();
        else if (this == D28XlargeSearch) onD28XlargeSearch();
        else if (this == C4LargeSearch) onC4LargeSearch();
        else if (this == C4XlargeSearch) onC4XlargeSearch();
        else if (this == C42XlargeSearch) onC42XlargeSearch();
        else if (this == C44XlargeSearch) onC44XlargeSearch();
        else if (this == C48XlargeSearch) onC48XlargeSearch();
        else if (this == R4LargeSearch) onR4LargeSearch();
        else if (this == R4XlargeSearch) onR4XlargeSearch();
        else if (this == R42XlargeSearch) onR42XlargeSearch();
        else if (this == R44XlargeSearch) onR44XlargeSearch();
        else if (this == R48XlargeSearch) onR48XlargeSearch();
        else if (this == R416XlargeSearch) onR416XlargeSearch();
        else if (this == I3LargeSearch) onI3LargeSearch();
        else if (this == I3XlargeSearch) onI3XlargeSearch();
        else if (this == I32XlargeSearch) onI32XlargeSearch();
        else if (this == I34XlargeSearch) onI34XlargeSearch();
        else if (this == I38XlargeSearch) onI38XlargeSearch();
        else if (this == I316XlargeSearch) onI316XlargeSearch();
        else if (this == R6GLargeSearch) onR6GLargeSearch();
        else if (this == R6GXlargeSearch) onR6GXlargeSearch();
        else if (this == R6G2XlargeSearch) onR6G2XlargeSearch();
        else if (this == R6G4XlargeSearch) onR6G4XlargeSearch();
        else if (this == R6G8XlargeSearch) onR6G8XlargeSearch();
        else if (this == R6G12XlargeSearch) onR6G12XlargeSearch();
        else if (this == M6GLargeSearch) onM6GLargeSearch();
        else if (this == M6GXlargeSearch) onM6GXlargeSearch();
        else if (this == M6G2XlargeSearch) onM6G2XlargeSearch();
        else if (this == M6G4XlargeSearch) onM6G4XlargeSearch();
        else if (this == M6G8XlargeSearch) onM6G8XlargeSearch();
        else if (this == M6G12XlargeSearch) onM6G12XlargeSearch();
        else if (this == C6GLargeSearch) onC6GLargeSearch();
        else if (this == C6GXlargeSearch) onC6GXlargeSearch();
        else if (this == C6G2XlargeSearch) onC6G2XlargeSearch();
        else if (this == C6G4XlargeSearch) onC6G4XlargeSearch();
        else if (this == C6G8XlargeSearch) onC6G8XlargeSearch();
        else if (this == C6G12XlargeSearch) onC6G12XlargeSearch();
        else if (this == R6GdLargeSearch) onR6GdLargeSearch();
        else if (this == R6GdXlargeSearch) onR6GdXlargeSearch();
        else if (this == R6Gd2XlargeSearch) onR6Gd2XlargeSearch();
        else if (this == R6Gd4XlargeSearch) onR6Gd4XlargeSearch();
        else if (this == R6Gd8XlargeSearch) onR6Gd8XlargeSearch();
        else if (this == R6Gd12XlargeSearch) onR6Gd12XlargeSearch();
        else if (this == R6Gd16XlargeSearch) onR6Gd16XlargeSearch();
        else if (this == T4GSmallSearch) onT4GSmallSearch();
        else if (this == T4GMediumSearch) onT4GMediumSearch();
        else otherwise(Value);
    }
}

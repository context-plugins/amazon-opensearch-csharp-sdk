using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record AimlOptionsInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NaturalLanguageQueryGenerationOptions")]
    public NaturalLanguageQueryGenerationOptionsInput? NaturalLanguageQueryGenerationOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3VectorsEngine")]
    public S3VectorsEngine? S3VectorsEngine { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessVectorAcceleration")]
    public ServerlessVectorAcceleration? ServerlessVectorAcceleration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

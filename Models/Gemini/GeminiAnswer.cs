using System.Text.Json.Serialization;

namespace DriveFinder.Models.Gemini;

// The JSON object Gemini returns. The property names must match the JSON schema in GeminiService.
public class GeminiAnswer
{
    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;

    [JsonPropertyName("answerFound")]
    public bool AnswerFound { get; set; }

    // 1-based indexes of the documents the answer came from, as numbered in the prompt
    [JsonPropertyName("sourceDocumentIndexes")]
    public List<int> SourceDocumentIndexes { get; set; } = [];
}

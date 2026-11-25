using System.Text.Json.Serialization;

namespace DriveFinder.Models.Claude;

// The JSON object Claude returns. The property names must match the JSON schema in ClaudeService.
public class ClaudeAnswer
{
    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;

    [JsonPropertyName("answerFound")]
    public bool AnswerFound { get; set; }

    // 1-based indexes of the documents the answer came from, as numbered in the prompt
    [JsonPropertyName("sourceDocumentIndexes")]
    public List<int> SourceDocumentIndexes { get; set; } = [];
}

namespace DriveFinder.Models.Gemini;

public class AskResponse
{
    public string Answer { get; set; } = string.Empty;

    public bool AnswerFound { get; set; }

    public List<AskSource> Sources { get; set; } = [];
}

namespace DriveFinder.Models.Claude;

public class AskSource
{
    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string? WebViewLink { get; set; }
}

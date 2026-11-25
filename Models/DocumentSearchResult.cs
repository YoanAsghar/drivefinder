namespace DriveFinder.Models;

public class DocumentSearchResult
{
    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string? WebViewLink { get; set; }

    public string MimeType { get; set; } = string.Empty;

    // Full text of the document, cut at Search:MaxDocumentCharacters when it is longer
    public string Content { get; set; } = string.Empty;

    // True when Content was cut because the document is longer than Search:MaxDocumentCharacters
    public bool IsTruncated { get; set; }

    public double Score { get; set; }
}

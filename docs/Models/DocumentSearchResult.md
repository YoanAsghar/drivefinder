# DocumentSearchResult

## Purpose

`DocumentSearchResult` is one search match with the **full text** of the file, not only the best chunk. It is returned by `ISearchService.SearchFullDocumentsAsync` and sent to Gemini by `GeminiService`. It is not stored in the database and not returned by the API.

## Properties

| Property | Type | Description |
|----------|------|-------------|
| `FileName` | `string` | Name of the file. |
| `FilePath` | `string` | Path of the file in Google Drive. |
| `WebViewLink` | `string?` | Link to open the file in Google Drive. |
| `MimeType` | `string` | MIME type of the file. |
| `Content` | `string` | Full text of the file (`DriveFile.ContentText`), cut at `Search:MaxDocumentCharacters` when longer. |
| `IsTruncated` | `bool` | `true` when `Content` was cut because the file is longer than `Search:MaxDocumentCharacters`. |
| `Score` | `double` | Cosine similarity of the file's best chunk with the query. Higher is closer. |

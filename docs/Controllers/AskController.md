# AskController

## Purpose

The `AskController` exposes the endpoint that answers a question about the content of Google Drive. It finds the most relevant documents with `SearchService.SearchFullDocumentsAsync` (full text of each file, not only the best chunk), then asks Gemini to answer using only those documents.

## Endpoints

### POST `/api/v1/Ask`

**Request Body:** `AskRequest`

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `question` | `string` | Yes | The question to answer. |

**Response:** `200 OK` — `AskResponse`

| Field | Type | Description |
|-------|------|-------------|
| `answer` | `string` | The answer, in the same language as the question. |
| `answerFound` | `bool` | `true` when the documents contained the answer. |
| `sources` | `AskSource[]` | Files the answer came from (`fileName`, `filePath`, `webViewLink`). |

When search finds no documents, the endpoint returns `answerFound: false` without calling Gemini.

**Error Responses:**

| Status Code | Condition |
|-------------|-----------|
| `400 Bad Request` | `question` is empty or whitespace. |
| `502 Bad Gateway` | Gemini could not answer (API error, rate limit, blocked or cut-off answer). The details are logged; the response only has a generic message. |
| `500 Internal Server Error` | The `GEMINI_API_KEY` environment variable is not set (the Gemini client cannot be created). |

## Dependencies

- **ISearchService** — Finds the 3 most relevant documents, with their full text.
- **IGeminiService** — Asks Gemini to answer from those documents.
- **ILogger<AskController>** — Logs Gemini errors.

## Implementation Details

Gemini returns the 1-based indexes of the documents it used. `GetSources` turns them back into files, removing duplicates and ignoring indexes outside the list.

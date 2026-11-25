# GeminiAnswer

## Purpose

`GeminiAnswer` is the JSON object Gemini returns from `GeminiService.AnswerAsync`. Gemini is forced to reply in this shape with a JSON schema sent with the request (`ResponseJsonSchema`). It is internal: the API returns `AskResponse`, not this class.

## Properties

| Property | JSON name | Type | Description |
|----------|-----------|------|-------------|
| `Answer` | `answer` | `string` | The answer written by Gemini. |
| `AnswerFound` | `answerFound` | `bool` | `true` when the documents contained the answer. |
| `SourceDocumentIndexes` | `sourceDocumentIndexes` | `List<int>` | 1-based indexes of the documents Gemini used, as numbered in the prompt. |

## Important Notes

The JSON names are set with `[JsonPropertyName]` and must match the schema built in `GeminiService.BuildAnswerSchema`. If a property is added or renamed here, the schema must be changed too.

# ClaudeAnswer

## Purpose

`ClaudeAnswer` is the JSON object Claude returns from `ClaudeService.AnswerAsync`. Claude is forced to reply in this shape with structured outputs (a JSON schema sent with the request). It is internal: the API returns `AskResponse`, not this class.

## Properties

| Property | JSON name | Type | Description |
|----------|-----------|------|-------------|
| `Answer` | `answer` | `string` | The answer written by Claude. |
| `AnswerFound` | `answerFound` | `bool` | `true` when the documents contained the answer. |
| `SourceDocumentIndexes` | `sourceDocumentIndexes` | `List<int>` | 1-based indexes of the documents Claude used, as numbered in the prompt. |

## Important Notes

The JSON names are set with `[JsonPropertyName]` and must match the schema built in `ClaudeService.BuildAnswerSchema`. If a property is added or renamed here, the schema must be changed too.

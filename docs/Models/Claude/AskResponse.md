# AskResponse

## Purpose

`AskResponse` is the response of `POST /api/v1/Ask`: the answer written by Claude and the files it came from. It is not stored in the database.

## Properties

| Property | Type | Description |
|----------|------|-------------|
| `Answer` | `string` | The answer to the question, in the same language as the question. When nothing was found, a message saying so. |
| `AnswerFound` | `bool` | `true` when the documents contained the answer. `false` when no documents were found or Claude could not find the answer in them. |
| `Sources` | `List<AskSource>` | The files the answer came from. Empty when `AnswerFound` is `false`. |

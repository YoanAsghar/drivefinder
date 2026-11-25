# AskRequest

## Purpose

`AskRequest` is the request body of `POST /api/v1/Ask`. It holds the question the user asks about the content of Google Drive. It is not stored in the database.

## Properties

| Property | Type | Description |
|----------|------|-------------|
| `Question` | `string` | The question to answer. Required, cannot be empty or whitespace. |

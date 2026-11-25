using DriveFinder.Models;
using DriveFinder.Models.Gemini;
using DriveFinder.Services;
using Google.GenAI;
using Microsoft.AspNetCore.Mvc;

namespace DriveFinder.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AskController : ControllerBase
{
    private const string NotFoundAnswer = "No documents related to the question were found.";

    private readonly ISearchService _searchService;
    private readonly IGeminiService _geminiService;
    private readonly ILogger<AskController> _logger;

    public AskController(ISearchService searchService, IGeminiService geminiService, ILogger<AskController> logger)
    {
        _searchService = searchService;
        _geminiService = geminiService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AskResponse>> Ask([FromBody] AskRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new { error = "Question is required." });
        }

        var documents = await _searchService.SearchFullDocumentsAsync(request.Question, cancellationToken);

        // Nothing to give Gemini, so there is no need to call it
        if (documents.Count == 0)
        {
            return Ok(new AskResponse { Answer = NotFoundAnswer, AnswerFound = false });
        }

        GeminiAnswer geminiAnswer;

        try
        {
            geminiAnswer = await _geminiService.AnswerAsync(request.Question, documents, cancellationToken);
        }
        catch (Exception exception) when (exception is ApiException or InvalidOperationException)
        {
            _logger.LogError(exception, "Gemini could not answer the question.");
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "The AI service could not answer the question." });
        }

        return Ok(new AskResponse
        {
            Answer = geminiAnswer.Answer,
            AnswerFound = geminiAnswer.AnswerFound,
            Sources = GetSources(geminiAnswer.SourceDocumentIndexes, documents)
        });
    }

    // Turns the 1-based document indexes from Gemini back into the files they point to.
    // Indexes outside the list are ignored.
    private static List<AskSource> GetSources(List<int> documentIndexes, List<DocumentSearchResult> documents)
    {
        return documentIndexes
            .Distinct()
            .Where(index => index >= 1 && index <= documents.Count)
            .Select(index => documents[index - 1])
            .Select(document => new AskSource
            {
                FileName = document.FileName,
                FilePath = document.FilePath,
                WebViewLink = document.WebViewLink
            })
            .ToList();
    }
}

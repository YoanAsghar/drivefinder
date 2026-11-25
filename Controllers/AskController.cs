using Anthropic.Exceptions;
using DriveFinder.Models;
using DriveFinder.Models.Claude;
using DriveFinder.Services;
using Microsoft.AspNetCore.Mvc;

namespace DriveFinder.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AskController : ControllerBase
{
    private const string NotFoundAnswer = "No se encontraron documentos relacionados con la pregunta.";

    private readonly ISearchService _searchService;
    private readonly IClaudeService _claudeService;
    private readonly ILogger<AskController> _logger;

    public AskController(ISearchService searchService, IClaudeService claudeService, ILogger<AskController> logger)
    {
        _searchService = searchService;
        _claudeService = claudeService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AskResponse>> Ask([FromBody] AskRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new { error = "Question is required." });
        }

        var documents = await _searchService.SearchAsync(request.Question, cancellationToken);

        // Nothing to give Claude, so there is no need to call it
        if (documents.Count == 0)
        {
            return Ok(new AskResponse { Answer = NotFoundAnswer, AnswerFound = false });
        }

        ClaudeAnswer claudeAnswer;

        try
        {
            claudeAnswer = await _claudeService.AnswerAsync(request.Question, documents, cancellationToken);
        }
        catch (Exception exception) when (exception is AnthropicException or InvalidOperationException)
        {
            _logger.LogError(exception, "Claude could not answer the question.");
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "The AI service could not answer the question." });
        }

        return Ok(new AskResponse
        {
            Answer = claudeAnswer.Answer,
            AnswerFound = claudeAnswer.AnswerFound,
            Sources = GetSources(claudeAnswer.SourceDocumentIndexes, documents)
        });
    }

    // Turns the 1-based document indexes from Claude back into the files they point to.
    // Indexes outside the list are ignored.
    private static List<AskSource> GetSources(List<int> documentIndexes, List<SearchResult> documents)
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

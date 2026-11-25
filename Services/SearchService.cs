using DriveFinder.Data;
using DriveFinder.Models;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;

namespace DriveFinder.Services;

public interface ISearchService
{
    Task<List<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default);

    Task<List<DocumentSearchResult>> SearchFullDocumentsAsync(string query, CancellationToken cancellationToken = default);
}

public class SearchService : ISearchService
{
    private const int MaxResults = 3;

    // Fetch more chunks than results, because several of the closest chunks can belong to the same file
    private const int CandidateChunkCount = 30;

    // About 25k tokens. Keeps the AI request small enough for the Gemini free tier.
    private const int DefaultMaxDocumentCharacters = 100000;

    private readonly IEmbeddingsService _embeddingsService;
    private readonly DriveFinderDbContext _dbContext;
    private readonly int _maxDocumentCharacters;

    public SearchService(IEmbeddingsService embeddingsService, DriveFinderDbContext dbContext, IConfiguration configuration)
    {
        _embeddingsService = embeddingsService;
        _dbContext = dbContext;
        _maxDocumentCharacters = configuration.GetValue<int?>("Search:MaxDocumentCharacters") ?? DefaultMaxDocumentCharacters;
    }

    public async Task<List<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var queryEmbedding = await _embeddingsService.CreateQueryEmbeddingAsync(query, cancellationToken);

        // Closest chunks first (smallest cosine distance)
        var closestChunks = await _dbContext.DriveFileChunks
            .Where(chunk => chunk.Embedding != null)
            .OrderBy(chunk => chunk.Embedding!.CosineDistance(queryEmbedding))
            .Take(CandidateChunkCount)
            .Select(chunk => new
            {
                chunk.DriveFileId,
                chunk.FileName,
                chunk.FilePath,
                chunk.MimeType,
                chunk.Index,
                chunk.Content,
                chunk.DriveFile!.WebViewLink,
                Distance = chunk.Embedding!.CosineDistance(queryEmbedding)
            })
            .ToListAsync(cancellationToken);

        // Keep only the best chunk of each file. The list is already sorted, so the first chunk of each file is its best one.
        var results = closestChunks
            .GroupBy(chunk => chunk.DriveFileId)
            .Select(fileChunks => fileChunks.First())
            .Take(MaxResults)
            .Select(chunk => new SearchResult
            {
                DriveFileId = chunk.DriveFileId,
                FileName = chunk.FileName,
                FilePath = chunk.FilePath,
                WebViewLink = chunk.WebViewLink,
                MimeType = chunk.MimeType,
                ChunkIndex = chunk.Index,
                Content = chunk.Content,
                Score = 1 - chunk.Distance
            })
            .ToList();

        return results;
    }

    public async Task<List<DocumentSearchResult>> SearchFullDocumentsAsync(string query, CancellationToken cancellationToken = default)
    {
        // Same ranking as SearchAsync: the best 3 files, best first
        var bestChunks = await SearchAsync(query, cancellationToken);

        var driveFileIds = bestChunks.Select(chunk => chunk.DriveFileId).ToList();

        // Read the full text of those files in one query
        var fullTextByFileId = await _dbContext.DriveFiles
            .Where(file => driveFileIds.Contains(file.Id))
            .ToDictionaryAsync(file => file.Id, file => file.ContentText, cancellationToken);

        var results = new List<DocumentSearchResult>();

        foreach (var chunk in bestChunks)
        {
            var fullText = fullTextByFileId.GetValueOrDefault(chunk.DriveFileId, string.Empty);
            var isTruncated = fullText.Length > _maxDocumentCharacters;

            results.Add(new DocumentSearchResult
            {
                FileName = chunk.FileName,
                FilePath = chunk.FilePath,
                WebViewLink = chunk.WebViewLink,
                MimeType = chunk.MimeType,
                Content = isTruncated ? fullText.Substring(0, _maxDocumentCharacters) : fullText,
                IsTruncated = isTruncated,
                Score = chunk.Score
            });
        }

        return results;
    }
}

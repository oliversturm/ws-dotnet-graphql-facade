using ArangoDBNetStandard;
using ArangoDBNetStandard.Transport.Http;
using QueryService.Data;

namespace QueryService.Services;

public class ArangoDbService
{
    private ArangoDBClient _client;
    private readonly string _host;
    private readonly string _username;
    private readonly string _password;
    private readonly string _databaseName = "social_comments";
    private readonly string _collectionName = "comments";

    public ArangoDbService(string host, string username, string password)
    {
        _host = host;
        _username = username;
        _password = password;

        // Initially connect to _system database
        var transport = HttpApiTransport.UsingBasicAuth(
            new Uri($"http://{host}:8529"),
            "_system",
            username,
            password
        );

        _client = new ArangoDBClient(transport);
    }

    public async Task InitializeDatabaseAsync()
    {
        try
        {
            // Check if database exists (using _system database connection)
            var databasesResponse = await _client.Database.GetDatabasesAsync();
            var databaseExists = databasesResponse.Result?.Contains(_databaseName) ?? false;

            if (!databaseExists)
            {
                // Create database
                await _client.Database.PostDatabaseAsync(new()
                {
                    Name = _databaseName
                });
            }

            // Now switch to the target database
            var transport = HttpApiTransport.UsingBasicAuth(
                new Uri($"http://{_host}:8529"),
                _databaseName,
                _username,
                _password
            );
            _client = new ArangoDBClient(transport);

            // Check if collection exists
            var collectionsResponse = await _client.Collection.GetCollectionsAsync();
            var collectionExists = collectionsResponse.Result?.Any(c => c.Name == _collectionName) ?? false;

            if (!collectionExists)
            {
                // Create collection
                await _client.Collection.PostCollectionAsync(new()
                {
                    Name = _collectionName
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing ArangoDB: {ex.Message}");
            throw;
        }
    }

    public async Task<SocialComment> CreateCommentAsync(SocialComment comment)
    {
        comment.CreatedAt = DateTime.UtcNow;
        comment.UpdatedAt = DateTime.UtcNow;

        var response = await _client.Document.PostDocumentAsync(
            _collectionName,
            comment
        );

        comment.Id = response._key;
        return comment;
    }

    public async Task<SocialComment?> UpdateCommentAsync(string id, string commentText)
    {
        var existingDoc = await _client.Document.GetDocumentAsync<SocialComment>(
            _collectionName,
            id
        );

        if (existingDoc == null)
        {
            return null;
        }

        existingDoc.Id = id; // Ensure Id is set from the _key
        existingDoc.Comment = commentText;
        existingDoc.UpdatedAt = DateTime.UtcNow;

        await _client.Document.PutDocumentAsync(
            $"{_collectionName}/{id}",
            existingDoc
        );

        return existingDoc;
    }

    public async Task<List<SocialComment>> GetCommentsByContextAsync(string context)
    {
        var query = @"
            FOR doc IN @@collection
            FILTER doc.Context == @context
            SORT doc.CreatedAt ASC
            RETURN MERGE(doc, { Id: doc._key })
        ";

        var bindVars = new Dictionary<string, object>
        {
            { "@collection", _collectionName },
            { "context", context }
        };

        var cursor = await _client.Cursor.PostCursorAsync<SocialComment>(
            query,
            bindVars
        );

        var results = new List<SocialComment>();
        results.AddRange(cursor.Result);

        // Handle pagination if there are more results
        var hasMore = cursor.HasMore;
        var cursorId = cursor.Id;

        while (hasMore)
        {
            var nextCursor = await _client.Cursor.PutCursorAsync<SocialComment>(cursorId);
            results.AddRange(nextCursor.Result);
            hasMore = nextCursor.HasMore;
            cursorId = nextCursor.Id;
        }

        return results;
    }
}

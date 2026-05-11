using Dapper;
using Moving.Application.Abstractions;
using Moving.Core.Entities;
using Moving.Core.Models;
using Npgsql;

namespace Moving.Infra.Repositories;

public sealed class PostgresInventoryRepository(string connectionString) : IInventoryRepository
{
    public async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = """
            CREATE TABLE IF NOT EXISTS boxes (
                number INTEGER PRIMARY KEY,
                label TEXT NOT NULL,
                color_hex TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS items (
                id UUID PRIMARY KEY,
                name TEXT NOT NULL,
                description TEXT NOT NULL,
                box_number INTEGER NOT NULL REFERENCES boxes(number),
                created_at TIMESTAMPTZ NOT NULL
            );

            CREATE TABLE IF NOT EXISTS item_embeddings (
                item_id UUID PRIMARY KEY REFERENCES items(id) ON DELETE CASCADE,
                embedding DOUBLE PRECISION[] NOT NULL
            );
            """;

        await connection.ExecuteAsync(new CommandDefinition(sql, cancellationToken: cancellationToken));

        for (var i = 1; i <= 24; i++)
        {
            var color = (i % 3) switch
            {
                0 => "#84DD15",
                1 => "#B0C9EA",
                _ => "#DAC49C"
            };

            const string seedSql = """
                INSERT INTO boxes(number, label, color_hex)
                VALUES (@Number, @Label, @ColorHex)
                ON CONFLICT (number) DO NOTHING;
                """;

            await connection.ExecuteAsync(new CommandDefinition(
                seedSql,
                new { Number = i, Label = $"Caixa {i}", ColorHex = color },
                cancellationToken: cancellationToken));
        }
    }

    public async Task<IReadOnlyList<StorageBox>> GetBoxesAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        const string sql = "SELECT number AS Number, label AS Label, color_hex AS ColorHex FROM boxes ORDER BY number;";

        var boxes = await connection.QueryAsync<StorageBox>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return boxes.ToList();
    }

    public async Task<bool> BoxExistsAsync(int boxNumber, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        const string sql = "SELECT EXISTS (SELECT 1 FROM boxes WHERE number = @BoxNumber);";

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { BoxNumber = boxNumber }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<StoredItem>> GetItemsAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        const string sql = "SELECT id, name, description, box_number AS BoxNumber, created_at AS CreatedAt FROM items ORDER BY created_at DESC;";

        var items = await connection.QueryAsync<StoredItem>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return items.ToList();
    }

    public async Task<StoredItem?> GetLatestItemByBoxAsync(int boxNumber, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        const string sql = """
            SELECT id, name, description, box_number AS BoxNumber, created_at AS CreatedAt
            FROM items
            WHERE box_number = @BoxNumber
            ORDER BY created_at DESC
            LIMIT 1;
            """;

        return await connection.QueryFirstOrDefaultAsync<StoredItem>(
            new CommandDefinition(sql, new { BoxNumber = boxNumber }, cancellationToken: cancellationToken));
    }

    public async Task<StoredItem> AddItemAsync(StoredItem item, double[] embedding, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        const string insertItem = """
            INSERT INTO items(id, name, description, box_number, created_at)
            VALUES (@Id, @Name, @Description, @BoxNumber, @CreatedAt);
            """;

        const string insertEmbedding = """
            INSERT INTO item_embeddings(item_id, embedding)
            VALUES (@ItemId, @Embedding)
            ON CONFLICT (item_id)
            DO UPDATE SET embedding = EXCLUDED.embedding;
            """;

        await connection.ExecuteAsync(new CommandDefinition(insertItem, item, transaction, cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition(insertEmbedding, new { ItemId = item.Id, Embedding = embedding }, transaction, cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
        return item;
    }

    public async Task<StoredItem> UpdateItemAsync(StoredItem item, double[] embedding, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        const string updateItem = """
            UPDATE items
            SET name = @Name,
                description = @Description,
                box_number = @BoxNumber,
                created_at = @CreatedAt
            WHERE id = @Id;
            """;

        const string upsertEmbedding = """
            INSERT INTO item_embeddings(item_id, embedding)
            VALUES (@ItemId, @Embedding)
            ON CONFLICT (item_id)
            DO UPDATE SET embedding = EXCLUDED.embedding;
            """;

        await connection.ExecuteAsync(new CommandDefinition(updateItem, item, transaction, cancellationToken: cancellationToken));
        await connection.ExecuteAsync(new CommandDefinition(upsertEmbedding, new { ItemId = item.Id, Embedding = embedding }, transaction, cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
        return item;
    }

    public async Task<IReadOnlyList<RetrievedItem>> RetrieveByEmbeddingAsync(double[] embedding, int topK, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);

        const string sql = """
            SELECT
                i.id,
                i.name,
                i.description,
                i.box_number AS BoxNumber,
                i.created_at AS CreatedAt,
                ie.embedding AS Embedding
            FROM items i
            INNER JOIN item_embeddings ie ON ie.item_id = i.id;
            """;

        var rows = await connection.QueryAsync<SearchRow>(new CommandDefinition(sql, cancellationToken: cancellationToken));

        return rows
            .Select(row => new RetrievedItem
            {
                Item = new StoredItem
                {
                    Id = row.Id,
                    Name = row.Name,
                    Description = row.Description,
                    BoxNumber = row.BoxNumber,
                    CreatedAt = row.CreatedAt
                },
                Score = CosineSimilarity(embedding, row.Embedding)
            })
            .OrderByDescending(x => x.Score)
            .Take(Math.Max(1, topK))
            .ToList();
    }

    private static double CosineSimilarity(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        var length = Math.Min(a.Count, b.Count);
        if (length == 0)
        {
            return 0;
        }

        double dot = 0;
        double normA = 0;
        double normB = 0;

        for (var i = 0; i < length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        var denominator = Math.Sqrt(normA) * Math.Sqrt(normB);
        return denominator == 0 ? 0 : dot / denominator;
    }

    private sealed class SearchRow
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int BoxNumber { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public double[] Embedding { get; init; } = [];
    }
}

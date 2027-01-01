using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using Microsoft.Data.SqlClient;

namespace LibraryManagement.Infrastructure.Repositories;

public sealed class SqlBookRepository : IBookRepository
{
    private readonly string _connectionString;

    public SqlBookRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<Book>> SearchAsync(string? keyword, CancellationToken ct = default)
    {
        const string sql = """
            SELECT Id, Code, Title, Author, Category, TotalCopies, AvailableCopies
            FROM dbo.Books
            WHERE IsDeleted = 0
              AND (@Kw = N'' OR Code LIKE @Like OR Title LIKE @Like OR Author LIKE @Like)
            ORDER BY Id DESC;
            """;

        var list = new List<Book>();
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn);
        var kw = (keyword ?? string.Empty).Trim();
        cmd.Parameters.AddWithValue("@Kw", kw);
        cmd.Parameters.AddWithValue("@Like", $"%{kw}%");

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new Book
            {
                Id = reader.GetInt32(0),
                Code = reader.GetString(1),
                Title = reader.GetString(2),
                Author = reader.GetString(3),
                Category = reader.GetString(4),
                TotalCopies = reader.GetInt32(5),
                AvailableCopies = reader.GetInt32(6)
            });
        }

        return list;
    }

    public async Task<int> AddAsync(Book book, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO dbo.Books (Code, Title, Author, Category, TotalCopies, AvailableCopies)
            OUTPUT INSERTED.Id
            VALUES (@Code, @Title, @Author, @Category, @TotalCopies, @AvailableCopies);
            """;

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Code", book.Code.Trim());
        cmd.Parameters.AddWithValue("@Title", book.Title.Trim());
        cmd.Parameters.AddWithValue("@Author", book.Author.Trim());
        cmd.Parameters.AddWithValue("@Category", book.Category.Trim());
        cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
        cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);

        return (int)(await cmd.ExecuteScalarAsync(ct))!;
    }

    public async Task UpdateAsync(Book book, CancellationToken ct = default)
    {
        const string sql = """
            UPDATE dbo.Books
            SET Code = @Code,
                Title = @Title,
                Author = @Author,
                Category = @Category,
                TotalCopies = @TotalCopies,
                AvailableCopies = @AvailableCopies
            WHERE Id = @Id AND IsDeleted = 0;
            """;

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", book.Id);
        cmd.Parameters.AddWithValue("@Code", book.Code.Trim());
        cmd.Parameters.AddWithValue("@Title", book.Title.Trim());
        cmd.Parameters.AddWithValue("@Author", book.Author.Trim());
        cmd.Parameters.AddWithValue("@Category", book.Category.Trim());
        cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
        cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);

        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task SoftDeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE dbo.Books SET IsDeleted = 1 WHERE Id = @Id;";

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}

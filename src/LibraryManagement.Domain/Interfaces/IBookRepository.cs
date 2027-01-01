using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> SearchAsync(string? keyword, CancellationToken ct = default);
    Task<int> AddAsync(Book book, CancellationToken ct = default);
    Task UpdateAsync(Book book, CancellationToken ct = default);
    Task SoftDeleteAsync(int id, CancellationToken ct = default);
}

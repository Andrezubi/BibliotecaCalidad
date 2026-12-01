using Backend.Models;

namespace Backend.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);

    Task<bool> UsernameExistsAsync(string username);

    Task<bool> CiExistsAsync(int ci, string? complement);

    Task AddAsync(User user);

    Task SaveChangesAsync();

    Task<IEnumerable<User>> GetReadersAsync();

    Task<IReadOnlyList<User>> SearchReadersAsync(string search, int offset, int? readerId);
}
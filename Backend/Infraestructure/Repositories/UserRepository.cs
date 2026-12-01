using Backend.Domain.Interfaces;
using Backend.Infraestructure.Persistence;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infraestructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly LibraryDbcontext _context;

    public UserRepository(LibraryDbcontext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(u => u.Username == username);
    }

    public async Task<bool> CiExistsAsync(
        int ci,
        string? complement)
    {
        var normalizedComplement = complement ?? string.Empty;

        return await _context.Users
            .AnyAsync(u =>
                u.Ci == ci &&
                (u.Complement ?? string.Empty) == normalizedComplement
            );
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<User>> GetReadersAsync()
    {
        return await _context.Users
            // Mostrar todos los lectores activos, aunque ya tengan préstamos.
            // Las multas pendientes tampoco restringen el listado.
            .Where(u => u.Role == "User" && (u.IsActive ?? false)
                && u.IsLibraryComputerUser == false)
            .OrderBy(u => u.FirstName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<User>> SearchReadersAsync(
        string search, int offset, int? readerId)
    {
        var query = _context.Users.AsNoTracking()
            .Where(u => u.Role == "User" && (u.IsActive ?? false)
                && !u.IsLibraryComputerUser);

        if (readerId.HasValue)
        {
            query = query.Where(u => u.Id == readerId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u => u.FirstName.Contains(search)
                || u.LastName.Contains(search)
                || u.Username.Contains(search)
                || (u.FirstName + " " + u.LastName).Contains(search));
        }

        // La sexta fila permite saber si hay otra pagina, sin contar toda la tabla.
        return await query.OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName).ThenBy(u => u.Id)
            .Skip(offset).Take(6).ToListAsync();
    }
}
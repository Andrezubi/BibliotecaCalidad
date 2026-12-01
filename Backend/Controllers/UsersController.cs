using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request)
    {
        try
        {
            var userId =
                await _userService.RegisterAsync(request);

            return Ok(new
            {
                message = "Usuario registrado correctamente.",
                userId
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("readers")]
    public async Task<IActionResult> GetReaders()
    {
        var readers = await _userService.GetReadersAsync();
        return Ok(readers);
    }

    [HttpGet("readers/search")]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> SearchReaders(
        [FromQuery] string? q = null, [FromQuery] int page = 0,
        [FromQuery] int? readerId = null)
    {
        if (page < 0 || page > 1000000 || (readerId.HasValue &&
            (readerId.Value <= 0 || readerId.Value > ushort.MaxValue)))
            return BadRequest(new { message = "Parametros de busqueda invalidos." });

        var readers = await _userService.SearchReadersAsync(
            (q ?? string.Empty).Trim(), readerId.HasValue ? 0 : page * 5, readerId);
        return Ok(new { items = readers.Take(5), hasMore = readers.Count > 5 });
    }
}
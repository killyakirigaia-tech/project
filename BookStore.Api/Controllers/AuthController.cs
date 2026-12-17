using BookStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers
{
    /// <summary>
    /// Контроллер авторизации пользователей терминала.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context) => _context = context;

        public record LoginRequest(string Login, string Password);

        /// <summary>
        /// Проверяет логин и пароль и возвращает данные пользователя с ролью.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == request.Login && u.Password == request.Password);

            if (user == null)
                return Unauthorized("Неверный логин или пароль.");

            return Ok(new
            {
                user.UserId,
                user.FullName,
                RoleName = user.Role?.RoleName ?? string.Empty
            });
        }
    }
}

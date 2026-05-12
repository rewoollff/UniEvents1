using Microsoft.AspNetCore.Mvc;
using System.Linq;
using UniEvents.Data;
using UniEvents.Models;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User login)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Email == login.Email && u.Password == login.Password);

        if (user == null)
            return Unauthorized(new { message = "خطأ في البريد أو كلمة السر" });

        return Ok(new { message = "تم تسجيل الدخول بنجاح", name = user.Name });
    }
}
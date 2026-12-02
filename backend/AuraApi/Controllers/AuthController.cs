using System.Security.Claims;
using AuraApi.Data;
using AuraApi.Dtos;
using AuraApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AuraApi.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserProfile>> Register(Credentials input, CancellationToken ct)
    {
        var user = new AppUser { Email = input.Email, NormalizedEmail = input.Email.ToUpperInvariant() };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Problem(detail: "Email này đã được đăng ký.", statusCode: StatusCodes.Status409Conflict);
        }
        return StatusCode(StatusCodes.Status201Created, new UserProfile(user.Id, user.Email));
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserProfile>> Login(Credentials input, CancellationToken ct)
    {
        var normalizedEmail = input.Email.ToUpperInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);
        var result = user is null ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password);
        if (user is null || result == PasswordVerificationResult.Failed)
            return Problem(detail: "Email hoặc mật khẩu không đúng.", statusCode: StatusCodes.Status401Unauthorized);

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, input.Password);
            await db.SaveChangesAsync(ct);
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
        return Ok(new UserProfile(user.Id, user.Email));
    }

    [Authorize, HttpGet("me")]
    public async Task<ActionResult<UserProfile>> Me(CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return Unauthorized();
        var profile = await db.Users.Where(u => u.Id == id)
            .Select(u => new UserProfile(u.Id, u.Email)).SingleOrDefaultAsync(ct);
        return profile is null ? Unauthorized() : Ok(profile);
    }

    [HttpDelete("session")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}

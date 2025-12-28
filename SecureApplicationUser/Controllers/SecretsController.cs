using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureApplicationUser.Models;
using System.Security.Claims;

namespace SecureApplicationUser.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecretsController(AppDbContext db) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSecretDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var secret = new SecretItem
            {
                Title = dto.Title.Trim(),
                Content = dto.Content, // keep raw; encode at presentation if needed
                OwnerUserId = userId
            };

            db.Secrets.Add(secret);
            await db.SaveChangesAsync();
            return Ok(new { secret.Id });
        }

        [Authorize]
        [HttpGet("mine")]
        public async Task<IActionResult> Mine()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var mySecrets = await db.Secrets
                .Where(s => s.OwnerUserId == userId)
                .Select(s => new { s.Id, s.Title, s.Content })
                .ToListAsync(); 

            return Ok(mySecrets);
        }

        // RBAC: only Admin can list all secrets
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> All()
        {
            var all = await db.Secrets
                .Select(s => new { s.Id, s.Title, s.OwnerUserId })
                .ToListAsync();

            return Ok(all);
        }
    }
}

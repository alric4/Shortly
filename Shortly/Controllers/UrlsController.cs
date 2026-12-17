using Microsoft.AspNetCore.Mvc;
using Shortly.Data;
using Microsoft.EntityFrameworkCore;
using Shortly.Models;
using Shortly.Dtos;

namespace Shortly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlsController : ControllerBase
    {
        public readonly AppDbContext _context;

        public UrlsController(AppDbContext context)
        {
            _context = context;
        }

        private string GenerateShortCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[Random.Shared.Next(s.Length)]).ToArray());
        }

        private async Task<string> GenerateUniqueShortCodeAsync()
        {
            string code;
            do { code = GenerateShortCode(); }
            while (await _context.UrlMappings.AnyAsync(u => u.ShortCode == code));
            return code;
        }
        [HttpPost]
        public async Task<IActionResult> CreateShortUrl([FromBody] CreateUrlDto dto)
        {
            var shortCode = await GenerateUniqueShortCodeAsync();
            var urlMapping = new UrlMapping
            {
                OriginalUrl = dto.OriginalUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0,
                IsActive = true
            };
            _context.UrlMappings.Add(urlMapping);
            await _context.SaveChangesAsync();
            return Ok(new { ShortUrl = $"{Request.Scheme}://{Request.Host}/{shortCode}" });
        }
    }
}

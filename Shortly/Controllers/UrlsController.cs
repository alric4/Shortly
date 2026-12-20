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
        private readonly AppDbContext _context;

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

            if (!Uri.TryCreate(dto.OriginalUrl, UriKind.Absolute, out var uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
            {
                return BadRequest("Sadece http ve https adresleri kabul edilir.");
            }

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

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetById), new { id = urlMapping.Id }, new { ShortUrl = $"{Request.Scheme}://{Request.Host}/{urlMapping.ShortCode}" });
                }
                catch (DbUpdateException)
                {
                    urlMapping.ShortCode = await GenerateUniqueShortCodeAsync();
                }
            }

            return StatusCode(500, "Kısa kod üretilemedi, tekrar deneyin.");
        }
        private static UrlResponseDto MapToDto(UrlMapping url)
        {
            var responseDto = new UrlResponseDto
            {
                Id = url.Id,
                OriginalUrl = url.OriginalUrl,
                ShortCode = url.ShortCode,
                CreatedAt = url.CreatedAt,
                ClickCount = url.ClickCount,
                IsActive = url.IsActive
            };

            return responseDto;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var urls = await _context.UrlMappings
                    .OrderByDescending(u => u.CreatedAt)
                     .ToListAsync();
                     
            return Ok(urls.Select(MapToDto));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var url = await _context.UrlMappings.FindAsync(id);
            if (url == null) return NotFound();
            return Ok(MapToDto(url));
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var urlMapping = await _context.UrlMappings.FindAsync(id);
            if (urlMapping == null)
            {
                return NotFound();
            }
            urlMapping.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

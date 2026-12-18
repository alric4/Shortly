using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shortly.Data;

namespace Shortly.Controllers
{
    [ApiController]
    public class RedirectController : ControllerBase
    {
        private readonly AppDbContext _context;


        public RedirectController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> RedirectToOriginalUrl(string shortCode)
        {
            var urlMapping = await _context.UrlMappings.FirstOrDefaultAsync(u => u.ShortCode == shortCode && u.IsActive);
            if (urlMapping == null)
            {
                return NotFound();
            }
            urlMapping.ClickCount++;
            await _context.SaveChangesAsync();
            return Redirect(urlMapping.OriginalUrl);

        }
    }
}

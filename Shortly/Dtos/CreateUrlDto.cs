using System.ComponentModel.DataAnnotations;

namespace Shortly.Dtos
{
    public class CreateUrlDto
    {
        [Required]
        [MaxLength(2048)]
        [Url]
        public string OriginalUrl { get; set; } = string.Empty;
    }
}

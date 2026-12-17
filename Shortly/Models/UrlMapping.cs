namespace Shortly.Models
{
    public class UrlMapping
    {
        public int Id { get; private set; }
        public string OriginalUrl { get;  set; } = string.Empty;
        public string ShortCode { get;  set; } = string.Empty;
        public DateTime CreatedAt { get;  set; }
        public int ClickCount { get;  set; }
        public bool IsActive { get;  set; }

    }
}

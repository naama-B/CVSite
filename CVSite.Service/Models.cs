namespace CVSite.Service
{
    // מידע על repository בתיק העבודות
    public class RepositoryInfo
    {
        public string Name { get; set; }
        public List<string> Languages { get; set; } = new();
        public DateTimeOffset? LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public string HtmlUrl { get; set; }
        public string Homepage { get; set; }
    }

    // תוצאה של חיפוש ציבורי
    public class RepositorySearchResult
    {
        public string Name { get; set; }
        public string Owner { get; set; }
        public string Language { get; set; }
        public int Stars { get; set; }
        public string HtmlUrl { get; set; }
    }
}
namespace SpaceNews
{
    public class Article
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Summary { get; set; }
        public string? Url { get; set; }
        public string? Image_Url { get; set; }
        public string? News_Site { get; set; }
        public DateTime Published_At { get; set; }
    }

    public class ArticleResponse
    {
        public int Count { get; set; }
        public string? Next { get; set; }
        public string? Previous { get; set; }

        public List<Article> Results { get; set; }
            = new List<Article>();
    }
}
namespace PersonalHabits.Web.Models
{
    public class RelatedArticleViewModel
    {
        public string Category { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string Url { get; set; } = "";
        public string? ImageUrl { get; set; }
    }
}

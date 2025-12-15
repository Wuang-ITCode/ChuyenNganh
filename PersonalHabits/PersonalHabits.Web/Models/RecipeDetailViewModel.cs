using System.Collections.Generic;

namespace PersonalHabits.Web.Models.Recipe
{
    public class RecipeDetailViewModel
    {
        public string Title { get; set; } = "";

        //public string Name { get; set; } = "";

        public string ChefBadgeText { get; set; } = "Chef Recommend";
        public string YoutubeEmbedUrl { get; set; } = ""; 

        public string Serving { get; set; } = "4 người";
        public string Time { get; set; } = "30 phút";
        public string Difficulty { get; set; } = "Dễ";
        public string CaloriesText { get; set; } = "bữa sáng: 600kcal";

        public string Description { get; set; } = "";

        public List<string> IngredientsLeft { get; set; } = new();
        public List<string> IngredientsRight { get; set; } = new();

        public List<string> PrepSteps { get; set; } = new();
        public List<string> CookSteps { get; set; } = new();
        public List<string> HowToUse { get; set; } = new();

        public List<string> Tips { get; set; } = new();
    }
}

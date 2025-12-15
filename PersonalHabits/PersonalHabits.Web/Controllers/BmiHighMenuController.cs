using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    [Authorize] // bỏ nếu không cần đăng nhập
    public class BmiHighMenuController : Controller
    {
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "BMI cao (thừa cân / béo phì)",
                Description = "Giảm dần calo, tăng rau xanh, hạn chế đường & chất béo bão hòa.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Salad ức gà sốt chanh",
                        ImageUrl = "/images/bmihigh/salad-uc-ga-sot-chanh.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "15 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=Y2m4mQ0fQ9k"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cá hấp + rau luộc",
                        ImageUrl = "/images/bmihigh/ca-hap-rau-luoc.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "25 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=2b9fG1m1rJ0"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Canh bí đao nấu tôm",
                        ImageUrl = "/images/bmihigh/canh-bi-dao-nau-tom.jpg",
                        Serving = "2 người",
                        Difficulty = "Dễ",
                        Time = "20 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=6r3m3b0nK5c"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Yến mạch qua đêm (overnight oats)",
                        ImageUrl = "/images/bmihigh/overnight-oats.jpg",
                        Serving = "1 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=1m0m0o9pK2w"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Bún gạo lứt trộn rau",
                        ImageUrl = "/images/bmihigh/bun-gao-lut-tron-rau.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "15 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=4d0p2m9nL8E"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Trà gừng chanh (không đường)",
                        ImageUrl = "/images/bmihigh/tra-gung-chanh.jpg",
                        Serving = "1 người",
                        Difficulty = "Dễ",
                        Time = "5 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=3n2m2o1pQ4A"
                    },
                }
            };

            return View("~/Views/Home/BmiHighMenu.cshtml", model);
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    [Authorize] // bỏ nếu không cần đăng nhập
    public class BmiNormalMenuController : Controller
    {
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "BMI bình thường",
                Description = "Thực đơn cân bằng giúp duy trì cân nặng hiện tại.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Cơm gạo lứt + ức gà áp chảo",
                        ImageUrl = "/images/bminormal/com-gao-lut-uc-ga.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "25 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=1B3lLh8n9dE"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Salad cá ngừ trứng luộc",
                        ImageUrl = "/images/bminormal/salad-ca-ngu-trung.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "15 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=0g0b2xQm7oY"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Canh rau ngót thịt bằm",
                        ImageUrl = "/images/bminormal/canh-rau-ngot-thit-bam.jpg",
                        Serving = "2 người",
                        Difficulty = "Dễ",
                        Time = "20 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=7WcGd7nVb3E"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cá hấp gừng hành",
                        ImageUrl = "/images/bminormal/ca-hap-gung-hanh.jpg",
                        Serving = "2 người",
                        Difficulty = "Dễ",
                        Time = "25 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=K2m9b6pE5yI"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Bún thịt nướng (ít mỡ)",
                        ImageUrl = "/images/bminormal/bun-thit-nuong-it-mo.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Trung bình",
                        Time = "30 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=3v5Y7f0aQbU"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Sữa chua trái cây + hạt",
                        ImageUrl = "/images/bminormal/sua-chua-trai-cay-hat.jpg",
                        Serving = "1 phần",
                        Difficulty = "Dễ",
                        Time = "5 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=9d2GQ3m1aQk"
                    },
                }
            };

            return View("~/Views/Home/BmiNormalMenu.cshtml", model);
        }
    }
}

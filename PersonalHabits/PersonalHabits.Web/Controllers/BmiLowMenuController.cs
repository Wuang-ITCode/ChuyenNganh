using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    [Authorize] // bỏ nếu bạn muốn ai cũng xem được
    public class BmiLowMenuController : Controller
    {
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "BMI thấp (gầy)",
                Description = "Tăng năng lượng lành mạnh, ưu tiên carbs & protein tốt.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Cháo yến mạch sữa + chuối",
                        ImageUrl = "/images/bmilow/chao-yen-mach-sua-chuoi.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=5S9q4y8qk9k"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cơm gà xé + bơ",
                        ImageUrl = "/images/bmilow/com-ga-xe-bo.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "20 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=4o8a0vN7p8Y"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Sinh tố bơ sữa chua",
                        ImageUrl = "/images/bmilow/sinh-to-bo-sua-chua.jpg",
                        Serving = "1 ly",
                        Difficulty = "Dễ",
                        Time = "7 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=4D9c0m9uQqU"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Trứng ốp la + bánh mì + phô mai",
                        ImageUrl = "/images/bmilow/trung-opla-banhmi-phomai.jpg",
                        Serving = "1 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=3l2V0x9kYf8"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Mì ý sốt bò bằm",
                        ImageUrl = "/images/bmilow/mi-y-sot-bo-bam.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Trung bình",
                        Time = "25 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=9p3m0vL8B6w"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Khoai lang nướng + sữa",
                        ImageUrl = "/images/bmilow/khoai-lang-nuong-sua.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "25 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=2m0x7nK1KpQ"
                    }
                }
            };

            return View("~/Views/Home/BmiLowMenu.cshtml", model);
        }
    }
}

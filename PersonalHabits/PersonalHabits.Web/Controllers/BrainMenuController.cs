using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    public class BrainMenuController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "Hỗ trợ trí não",
                Description = "Tập trung vào omega-3, vitamin nhóm B, chất béo tốt.",
                Dishes =
                {
                    new NutritionDishViewModel
                    {
                        Name = "Bánh qui trái cây",
                        ImageUrl = "/images/brainmenu/banh-qui-trai-cay.jpg",
                        Serving = "1-4 Người",
                        Difficulty = "Dễ",
                        Time = "15 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=kL3O8BFmNlY"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cháo hàu",
                        ImageUrl = "/images/brainmenu/chao-hau.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "30 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=gmZO4q5r0Ek"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Miến măng trộn",
                        ImageUrl = "/images/brainmenu/mien-mang-tron.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Trung bình",
                        Time = "30 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=ANwTPxELZok"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Thịt kho",
                        ImageUrl = "/images/brainmenu/thit-kho.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=1JuAGCHO5v8"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Mì Ý bò băm",
                        ImageUrl = "/images/brainmenu/mi-y-bo-bam.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=1MSOpqrUlCc"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Sườn kho khoai tây",
                        ImageUrl = "/images/brainmenu/suon-kho-khoai-tay.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "30 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=DGzgT67-m4Q"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Phở tái lăn",
                        ImageUrl = "/images/brainmenu/pho-tai-lan.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=3B73t0ADpYg"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Trà sữa matcha khoai môn",
                        ImageUrl = "/images/brainmenu/tra-sua-matcha-khoai-mon.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=U3c3AEByL4k"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Rau củ luộc và cơm chiên giòn chấm kho quẹt",
                        ImageUrl = "/images/brainmenu/rau-cu-luoc-va-com-chien-gion-cham-kho-quet.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=bXBg1bf9gj0"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Canh bí đỏ đậu phộng",
                        ImageUrl = "/images/brainmenu/canh-bi-do-dau-phong.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "10 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=9-CvKeWvJFw"
                    },
                }
            };

            return View("~/Views/Home/BrainMenu.cshtml", model);
        }
    }
}

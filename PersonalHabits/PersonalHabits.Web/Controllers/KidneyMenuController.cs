using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    [Authorize] // bỏ dòng này nếu trang không cần đăng nhập
    public class KidneyMenuController : Controller
    {
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "Thận khỏe mạnh",
                Description = "Kiểm soát muối, đạm động vật, uống đủ nước. Ưu tiên món nhẹ, ít chế biến mặn.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Mề gà xào cay",
                        ImageUrl = "/images/kidney/me-ga-xao-cay.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=FMQOE6IhUmY"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Bông cải xào nước tương",
                        ImageUrl = "/images/kidney/bong-cai-xao-nuoc-tuong.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=0rGydcD6PwE"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Canh bí đao nấu sườn non",
                        ImageUrl = "/images/kidney/canh-bi-dao-nau-suon-non.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "40 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=B_8QOw49b8o"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Bún ốc",
                        ImageUrl = "/images/kidney/bun-oc.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=3SnRDOs_TAY"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Phở gà",
                        ImageUrl = "/images/kidney/pho-ga.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "30 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=Ildv1ncLJig"
                    },
                    new NutritionDishViewModel
                    {
                        Name = " Cà tím hấp nước tương tỏi",
                        ImageUrl = "/images/kidney/ca-tim-hap-nuoc-tuong-toi.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "20 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=vmJROnTXiEI"
                    },
                }
            };

            return View("~/Views/Home/KidneyMenu.cshtml",model);
        }
    }
}

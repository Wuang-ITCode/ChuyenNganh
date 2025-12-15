using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    [Authorize] // nếu trang bạn cần đăng nhập giống các trang khác
    public class LiverMenuController : Controller
    {
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "Gan khỏe mạnh",
                Description = "Thực đơn thanh lọc, hạn chế rượu bia, ưu tiên rau củ quả và món chế biến nhẹ cho gan.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Canh khổ qua",
                        ImageUrl = "/images/liver/canh-kho-qua.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "15 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=Na0vBD48m4M"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cá hồi áp chảo",
                        ImageUrl = "/images/liver/ca-hoi-ap-chao.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=sMuiAvGiWIQ"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Salad rau xanh",
                        ImageUrl = "/images/liver/salad-rau-xanh.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=dSPfPtN1w4o"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cá hấp nghệ",
                        ImageUrl = "/images/liver/ca-hap-nghe.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "25 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=6OdLBSviBlc"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Trà atiso",
                        ImageUrl = "/images/liver/tra-atiso.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "10 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=-18Zry4QT0I"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Cháo yến mạch",
                        ImageUrl = "/images/liver/chao-yen-mach.jpg",
                        Serving = "1-2 người",
                        Difficulty = "Dễ",
                        Time = "20 phút",
                        VideoUrl = "https://www.youtube.com/watch?v=SgOSiLvtfoI"
                    },
                }
            };

            return View("~/Views/Home/LiverMenu.cshtml",model);
        }
    }
}

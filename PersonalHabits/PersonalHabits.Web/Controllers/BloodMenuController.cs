using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;
using System.Collections.Generic;

namespace PersonalHabits.Web.Controllers
{
    public class BloodMenuController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "Bổ Máu",
                Description = "Thực đơn giàu sắt, vitamin B12 giúp tăng cường tạo máu.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Cơm tấm sườn cay",
                        ImageUrl = "/images/bloodmenu/com-tam-suon-tay.jpg",
                        Serving = "1-3 Người",
                        Difficulty = "Dễ",
                        Time = "30 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=OVb5uoDWspM"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Canh bông bí nấm kim châm",
                        ImageUrl = "/images/bloodmenu/canh-bong-bi-kim-cham.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=PKau4ABc-MU"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Thịt giò heo kho xá xị",
                        ImageUrl = "/images/bloodmenu/thit-gio-heo-kho-xa-xi.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=OGbLBu5kmAc"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Sò điệp nướng ba màu",
                        ImageUrl = "/images/bloodmenu/so-diep-nuong-ba-mau.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "30 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=bziw8FH9AA4"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Lươn kho sả ớt",
                        ImageUrl = "/images/bloodmenu/luon-kho-sa-ot.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=tcQb5Xw0s6k"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Bún bò gân",
                        ImageUrl = "/images/bloodmenu/bun-gan-bo.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "30 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=9KIIIWz8irU"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Cá hồi lúc lắc",
                        ImageUrl = "/images/bloodmenu/ca-hoi-luc-lac.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "40 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=MCznNfewVTw"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Vịt kho riềng ớt khô",
                        ImageUrl = "/images/bloodmenu/vit-kho-rieng-ot-kho.jpg",
                        Serving = "1-4 Người",
                        Difficulty = "Dễ",
                        Time = "15 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=xHg3s9hUXS0"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Viên xúc xích trứng cút chiên",
                        ImageUrl = "/images/bloodmenu/vien-xuc-xich-trung-cut-chien.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "5 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=U4g41OenUSA"
                    },

                    new NutritionDishViewModel
                    {
                        Name = "Cá hấp mồng tơi",
                        ImageUrl = "/images/bloodmenu/ca-hap-mong-toi.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        IsRecommended = true,
                        VideoUrl = "https://www.youtube.com/watch?v=lS0qH0l4gww"
                    },
                }
            };

            return View("~/Views/Home/BloodMenu.cshtml", model);
        }
    }
}

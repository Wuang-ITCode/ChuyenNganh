using Microsoft.AspNetCore.Mvc;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Controllers
{
    public class FatLossMenuController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new NutritionCategoryViewModel
            {
                Title = "Giảm khối mỡ thừa",
                Description = "Thực đơn ít calo, giàu chất xơ và protein giúp đốt mỡ hiệu quả.",
                Dishes = new List<NutritionDishViewModel>
                {
                    new NutritionDishViewModel
                    {
                        Name = "Salad táo phô mai",
                        ImageUrl = "/images/fatloss/salad-tao-pho-mai.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=dnIEJhhXge8"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Salad gà nướng thơm",
                        ImageUrl = "/images/fatloss/salad-ga-nuong-thom.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=grTsc7HYHJ0"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Đậu hủ kho nấm rơm",
                        ImageUrl = "/images/fatloss/dau-hu-kho-nam-rom.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=r3mIxBrHIaQ"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Miến trộn hải sản",
                        ImageUrl = "/images/fatloss/mien-tron-hai-san.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=YBzjPsV3v1E"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Hoành thánh tôm xốt vị Thái",
                        ImageUrl = "/images/fatloss/hoanh-thanh-tom-xot-vi-thai.jpg",
                        Serving = "1-3 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=Um6si4o8kn8"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Trà thạch vải hoa hồng",
                        ImageUrl = "/images/fatloss/tra-thach-vai-hoa-hong.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=1Ia33p-c4xU"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Canh bầu mồng tơi",
                        ImageUrl = "/images/fatloss/canh-bau-mong-toi.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=jWYF23s3pvE"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Bắp hạt chiên giòn",
                        ImageUrl = "/images/fatloss/bap-hat-chien-gion.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "10 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=cn7JYyb8-xM"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Canh tôm bồ ngót",
                        ImageUrl = "/images/fatloss/canh-tom-bo-ngot.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "20 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=5DptYBN1eME"
                    },
                    new NutritionDishViewModel
                    {
                        Name = "Tim heo nướng ngũ vị",
                        ImageUrl = "/images/fatloss/tim-heo-nuong-ngu-vi.jpg",
                        Serving = "1-2 Người",
                        Difficulty = "Dễ",
                        Time = "15 Phút",
                        VideoUrl = "https://www.youtube.com/watch?v=d4rcMuP__XA"
                    },
                }
            };

            return View("~/Views/Home/FatLossMenu.cshtml", model);
        }
    }
}

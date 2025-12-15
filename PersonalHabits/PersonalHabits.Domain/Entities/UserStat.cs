using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalHabits.Domain.Entities
{
    public class UserStat
    {
        public int Id { get; set; }

        // Liên kết với bảng AspNetUsers (UserId trong Identity)
        public string UserId { get; set; } = string.Empty;

        public DateTime Date { get; set; }  // Ngày thống kê
        public int Steps { get; set; }      // Số bước đi
        public double SleepHours { get; set; }  // Số giờ ngủ
        public double WaterLiters { get; set; } // Lượng nước (lít)
        public int HabitScore { get; set; }     // Điểm thói quen (0–100)
    }
}

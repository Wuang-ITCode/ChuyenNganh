using System;
using System.Collections.Generic;

namespace PersonalHabits.Web.Models
{
    public class BmiHistoryItem
    {
        public int Id { get; set; }  

        public DateTime CreatedAt { get; set; }
        public decimal Bmi { get; set; }
        public string Category { get; set; } = string.Empty;

        public decimal HeightCm { get; set; }
        public decimal WeightKg { get; set; }

        public string Risk { get; set; } = string.Empty;
    }

    public class BmiHistoryViewModel
    {
        public List<BmiHistoryItem> Items { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}

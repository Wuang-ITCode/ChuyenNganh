namespace PersonalHabits.Web.Models
{
    public class UserProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string Occupation { get; set; } = string.Empty;
        public decimal DefaultHeightCm { get; set; }
        public decimal DefaultWeightKg { get; set; }
    }
}

namespace PersonalHabits.Domain.Entities
{
    public class UserProfile
    {
        public string UserId { get; set; } = string.Empty;  // Khóa chính & FK tới AspNetUsers
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string Occupation { get; set; } = string.Empty;
        public decimal DefaultHeightCm { get; set; }
        public decimal DefaultWeightKg { get; set; }
    }
}

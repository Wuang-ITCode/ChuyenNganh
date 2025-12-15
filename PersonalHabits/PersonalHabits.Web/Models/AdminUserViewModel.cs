using System;
using System.ComponentModel.DataAnnotations;

namespace PersonalHabits.Web.Models
{
    public class AdminUserViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [Display(Name = "Tên đăng nhập")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        public string? PhoneNumber { get; set; }

        // ===== Thông tin profile =====
        [Display(Name = "Họ và tên")]
        public string? FullName { get; set; }

        [Display(Name = "Giới tính")]
        public string? Gender { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Nghề nghiệp")]
        public string? Occupation { get; set; }

        [Display(Name = "Chiều cao mặc định (cm)")]
        public decimal? DefaultHeightCm { get; set; }

        [Display(Name = "Cân nặng mặc định (kg)")]
        public decimal? DefaultWeightKg { get; set; }

        // ===== Role =====
        [Display(Name = "Vai trò")]
        public string Role { get; set; } = "User";

        // ===== Dùng khi tạo user mới =====
        [Display(Name = "Mật khẩu")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Mật khẩu ít nhất 6 ký tự")]
        public string? Password { get; set; }

        [Display(Name = "Xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string? ConfirmPassword { get; set; }
    }
}

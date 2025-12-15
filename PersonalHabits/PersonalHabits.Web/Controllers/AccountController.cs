using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHabits.Domain.Entities;
using PersonalHabits.Infrastructure.Data;
using PersonalHabits.Web.Models;
using PersonalHabits.Web.Services;

namespace PersonalHabits.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            AppDbContext context,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _emailService = emailService;
        }

        // =====================================================
        // 1️⃣ Đăng ký tài khoản
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction(nameof(Register));
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                await _signInManager.SignOutAsync();

            if (!ModelState.IsValid)
                return View("~/Views/Account/Register.cshtml", model);

            var existingUserName = await _userManager.FindByNameAsync(model.UserName);
            if (existingUserName != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập đã được sử dụng.");
                return View("~/Views/Account/Register.cshtml", model);
            }

            var existingEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingEmail != null)
            {
                ModelState.AddModelError("", "Email đã được sử dụng.");
                return View("~/Views/Account/Register.cshtml", model);
            }

            var user = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true // ✅ coi như đã xác minh
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View("~/Views/Account/Register.cshtml", model);
            }

            var createdUser = await _userManager.FindByNameAsync(model.UserName);
            if (createdUser == null)
            {
                ModelState.AddModelError("", "Không thể tạo tài khoản người dùng.");
                return View("~/Views/Account/Register.cshtml", model);
            }

            await _userManager.AddToRoleAsync(createdUser, "User");

            if (!await _context.UserProfiles.AnyAsync(p => p.UserId == createdUser.Id))
            {
                var profile = new UserProfile
                {
                    UserId = createdUser.Id,
                    Email = createdUser.Email!,
                    FullName = model.FullName,
                    Gender = model.Gender,
                    BirthDate = model.BirthDate,
                    Occupation = model.Occupation,
                    DefaultHeightCm = (decimal)(model.DefaultHeightCm ?? 0),
                    DefaultWeightKg = (decimal)(model.DefaultWeightKg ?? 0)
                };

                _context.UserProfiles.Add(profile);
                await _context.SaveChangesAsync();
            }

            TempData["RegisterSuccess"] = "✅ Đăng ký thành công! Hãy đăng nhập để tiếp tục.";
            return RedirectToAction("Login");
        }

        // =====================================================
        // 5️⃣ Đăng nhập
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                await _signInManager.SignOutAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                userName: model.UserName,
                password: model.Password,
                isPersistent: false,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Dashboard", "Admin");

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Sai mật khẩu hoặc thông tin đăng nhập.");
            return View(model);
        }

        // ===========================
        // 6️⃣ Quên mật khẩu & Reset
        // ===========================
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Vui lòng nhập email của bạn.");
                return View();
            }

            var users = await _userManager.Users
                .Where(u => u.Email == email)
                .ToListAsync();

            if (!users.Any())
            {
                ModelState.AddModelError("", "Không tìm thấy tài khoản với email này.");
                return View();
            }

            var user = users.First();

            // ✅ Bạn đã tắt xác minh email -> bỏ check EmailConfirmed để khỏi bị chặn
            // if (!user.EmailConfirmed) ...

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetUrl = Url.Action("ResetPassword", "Account",
                new { token, email = user.Email }, Request.Scheme);

            await _emailService.SendEmailAsync(user.Email!, "Đặt lại mật khẩu",
                $"<p>Bạn đã yêu cầu đặt lại mật khẩu cho tài khoản <strong>{user.UserName}</strong>.</p>" +
                $"<p>Nhấn vào liên kết bên dưới để đặt lại mật khẩu:</p>" +
                $"<a href='{resetUrl}'>Đặt lại mật khẩu</a>");

            ViewBag.Message = "📧 Email đặt lại mật khẩu đã được gửi!";
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
                return RedirectToAction("Login");

            return View(new ResetPasswordViewModel { Token = token, Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var users = await _userManager.Users
                .Where(u => u.Email == model.Email)
                .ToListAsync();

            if (!users.Any())
            {
                ModelState.AddModelError("", "Không tìm thấy tài khoản với email này.");
                return View(model);
            }

            var user = users.First();

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
            if (result.Succeeded)
            {
                TempData["RegisterSuccess"] = "✅ Mật khẩu đã được đặt lại. Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // =====================================================
        // ✅ 6.5️⃣ ĐỔI MẬT KHẨU (FIX 404 /Account/ChangePassword)
        // =====================================================
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (result.Succeeded)
            {
                await _signInManager.SignOutAsync();
                TempData["RegisterSuccess"] = "✅ Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "Account");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // =====================================================
        // 7️⃣ Đăng nhập bằng Google/Facebook
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { ReturnUrl = returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl ??= Url.Content("~/");

            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Lỗi đăng nhập: {remoteError}");
                return View("Login");
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction(nameof(Login));

            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false);
            if (result.Succeeded)
                return LocalRedirect(returnUrl);

            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name);

            if (email != null)
            {
                var user = new IdentityUser
                {
                    UserName = email.Split('@')[0],
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await _userManager.CreateAsync(user);
                if (createResult.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "User");
                    await _userManager.AddLoginAsync(user, info);
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    if (!await _context.UserProfiles.AnyAsync(p => p.UserId == user.Id))
                    {
                        _context.UserProfiles.Add(new UserProfile
                        {
                            UserId = user.Id,
                            FullName = name ?? user.UserName,
                            Email = user.Email!,
                            Gender = "Không xác định",
                            Occupation = "Người dùng Google"
                        });

                        await _context.SaveChangesAsync();
                    }

                    return LocalRedirect(returnUrl);
                }
            }

            ViewData["ErrorMessage"] = "Không thể đăng nhập bằng tài khoản này.";
            return View("Login");
        }

        // =====================================================
        // 8️⃣ Đăng xuất
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // =====================================================
        // 9️⃣ Hồ sơ người dùng
        // =====================================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
                return RedirectToAction("Register");

            var vm = new UserProfileViewModel
            {
                FullName = profile.FullName,
                Gender = profile.Gender,
                Email = profile.Email,
                BirthDate = profile.BirthDate,
                Occupation = profile.Occupation,
                DefaultHeightCm = profile.DefaultHeightCm,
                DefaultWeightKg = profile.DefaultWeightKg
            };

            return View(vm);
        }

        // =====================================================
        // 🔹 Chỉnh sửa hồ sơ
        // =====================================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
                return RedirectToAction("Profile");

            var vm = new UserProfileViewModel
            {
                FullName = profile.FullName,
                Gender = profile.Gender,
                Email = profile.Email,
                BirthDate = profile.BirthDate,
                Occupation = profile.Occupation,
                DefaultHeightCm = profile.DefaultHeightCm,
                DefaultWeightKg = profile.DefaultWeightKg
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(UserProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
                return RedirectToAction("Profile");

            profile.FullName = model.FullName;
            profile.Gender = model.Gender;
            profile.BirthDate = model.BirthDate;
            profile.Occupation = model.Occupation;
            profile.DefaultHeightCm = model.DefaultHeightCm;
            profile.DefaultWeightKg = model.DefaultWeightKg;

            _context.UserProfiles.Update(profile);
            await _context.SaveChangesAsync();

            TempData["ProfileUpdated"] = "✅ Thông tin của bạn đã được cập nhật thành công!";
            return RedirectToAction("Profile");
        }

        // =====================================================
        // 🔹 API cập nhật hồ sơ (AJAX)
        // =====================================================
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProfileAjax([FromBody] UserProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "Người dùng chưa đăng nhập." });

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
                return Json(new { success = false, message = "Không tìm thấy hồ sơ người dùng." });

            profile.FullName = model.FullName;
            profile.Gender = model.Gender;
            profile.BirthDate = model.BirthDate;
            profile.Occupation = model.Occupation;
            profile.DefaultHeightCm = model.DefaultHeightCm;
            profile.DefaultWeightKg = model.DefaultWeightKg;

            _context.UserProfiles.Update(profile);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "✅ Cập nhật thông tin thành công!",
                data = new
                {
                    model.FullName,
                    model.Gender,
                    model.BirthDate,
                    model.Occupation,
                    model.DefaultHeightCm,
                    model.DefaultWeightKg
                }
            });
        }
    }
}

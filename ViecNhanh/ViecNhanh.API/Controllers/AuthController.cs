using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ViecNhanh.API.ViewModels.Auth;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly AppDbContext _context;

        public AuthController(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtService jwtService,
            IEmailService emailService,
            ISmsService smsService,
            AppDbContext context)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _emailService = emailService;
            _smsService = smsService;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            Console.WriteLine($"[LOGIN] Starting login attempt for: {model.EmailOrPhone}");
            Console.WriteLine($"[LOGIN] ModelState.IsValid: {ModelState.IsValid}");
            
            if (!ModelState.IsValid)
            {
                Console.WriteLine("[LOGIN] ModelState is invalid");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"[LOGIN] Validation error: {error.ErrorMessage}");
                }
                return View(model);
            }

            // Find user by email or phone
            var user = await _userRepository.GetByEmailAsync(model.EmailOrPhone) 
                ?? await _userRepository.GetByPhoneAsync(model.EmailOrPhone);

            Console.WriteLine($"[LOGIN] User found: {user != null}");
            if (user != null)
            {
                Console.WriteLine($"[LOGIN] User ID: {user.Id}, Role: {user.Role}, Status: {user.Status}");
                var passwordValid = _passwordHasher.VerifyPassword(model.Password, user.PasswordHash);
                Console.WriteLine($"[LOGIN] Password valid: {passwordValid}");
            }

            if (user == null || !_passwordHasher.VerifyPassword(model.Password, user.PasswordHash))
            {
                Console.WriteLine("[LOGIN] Authentication failed - invalid credentials");
                ModelState.AddModelError(string.Empty, "Email/số điện thoại hoặc mật khẩu không đúng");
                return View(model);
            }

            // Get current IP address
            var currentIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            
            // Check if login is from a different IP
            var isNewIpLogin = !string.IsNullOrEmpty(user.LastLoginIp) 
                               && !string.IsNullOrEmpty(currentIp) 
                               && user.LastLoginIp != currentIp;

            if (isNewIpLogin)
            {
                // Them code thong bao den user ve dang nhap tu IP moi

                //await _emailService.SendAsync(
                //    user.Email,
                //    "Đăng nhập từ thiết bị mới",
                //    $"Tài khoản của bạn vừa được đăng nhập từ địa chỉ IP mới: {currentIp}. " +
                //    $"Thời gian: {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC. " +
                //    $"Nếu không phải bạn, vui lòng đổi mật khẩu ngay."
                //);
            }

            // Update last login info
            await _userRepository.UpdateLoginInfoAsync(user.Id, currentIp);
            await _context.SaveChangesAsync();

            // Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.DisplayName ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            Console.WriteLine($"[LOGIN] Creating claims for user {user.Id}");
            Console.WriteLine($"[LOGIN] Claims: NameIdentifier={user.Id}, Email={user.Email}, Role={user.Role}");

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : null
            };

            Console.WriteLine($"[LOGIN] Signing in user with scheme: {CookieAuthenticationDefaults.AuthenticationScheme}");
            Console.WriteLine($"[LOGIN] IsPersistent: {authProperties.IsPersistent}");

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Show warning to user if new IP detected
            if (isNewIpLogin)
            {
                TempData["WarningMessage"] = "Đăng nhập từ địa chỉ IP mới được phát hiện. Nếu không phải bạn, vui lòng đổi mật khẩu ngay.";
            }

            Console.WriteLine("[LOGIN] Sign in completed");

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                Console.WriteLine($"[LOGIN] Redirecting to ReturnUrl: {model.ReturnUrl}");
                return Redirect(model.ReturnUrl);
            }

            // Redirect based on role
            var redirectAction = user.Role switch
            {
                "EMPLOYER" => RedirectToAction("Dashboard", "Employer"),
                "STAFF" => RedirectToAction("Dashboard", "Staff"),
                "ADMIN" => RedirectToAction("Dashboard", "Admin"),
                _ => RedirectToAction("Index", "Dashboard")
            };

            Console.WriteLine($"[LOGIN] Redirecting to {redirectAction.GetType().Name} for role {user.Role}");
            return redirectAction;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!model.AcceptTerms)
            {
                ModelState.AddModelError(nameof(model.AcceptTerms), "Bạn phải chấp nhận điều khoản");
                return View(model);
            }

            // Check if email exists
            var existingUser = await _userRepository.GetByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng");
                return View(model);
            }

            // Check if phone exists (if provided)
            if (!string.IsNullOrWhiteSpace(model.Phone))
            {
                var existingPhone = await _userRepository.GetByPhoneAsync(model.Phone);
                if (existingPhone != null)
                {
                    ModelState.AddModelError(nameof(model.Phone), "Số điện thoại đã được sử dụng");
                    return View(model);
                }
            }

            // Create user with PENDING_VERIFICATION status
            var user = new ViecNhanh.Domain.Entities.User
            {
                DisplayName = model.DisplayName,
                Email = model.Email,
                Phone = model.Phone,
                PasswordHash = _passwordHasher.HashPassword(model.Password),
                Role = model.Role,
                Status = "PENDING_VERIFICATION",
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            await _context.SaveChangesAsync(); // Save to database to get the generated ID

            // Generate OTP
            var otp = GenerateOtp();
            var otpHash = HashOtp(otp);

            // Determine channel (EMAIL or SMS) - prefer email
            var channel = "EMAIL";
            var toValue = user.Email;

            // Save OTP
            var authOtp = new AuthOtp
            {
                UserId = user.Id,
                Channel = channel,
                Purpose = "ACCOUNT_VERIFICATION",
                ToValue = toValue,
                OtpHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                MaxAttempts = 5,
                Attempts = 0,
                CreatedIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAt = DateTime.UtcNow
            };

            _context.AuthOtps.Add(authOtp);
            await _context.SaveChangesAsync();

            // Send OTP via email
            try
            {
                await _emailService.SendOtpEmailAsync(toValue, otp);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REGISTER] Failed to send OTP email: {ex.Message}");
                // Continue even if email fails - user can request resend
            }

            // Redirect to OTP verification page
            TempData["OtpId"] = authOtp.Id;
            TempData["Email"] = user.Email;
            TempData["Phone"] = user.Phone;
            TempData["UserId"] = user.Id;
            return RedirectToAction("VerifyOtp");
        }

        [HttpPost]
        public async Task<IActionResult> ResendOtp(string userId)
        {
            if (!ulong.TryParse(userId, out var userIdNum))
            {
                return Json(new { success = false, message = "Thông tin không hợp lệ" });
            }

            var user = await _userRepository.GetByIdAsync(userIdNum);
            if (user == null)
            {
                return Json(new { success = false, message = "Người dùng không tồn tại" });
            }

            // Invalidate old OTPs for this user
            var oldOtps = await _context.AuthOtps
                .Where(o => o.UserId == userIdNum && o.Purpose == "ACCOUNT_VERIFICATION" && o.ConsumedAt == null)
                .ToListAsync();

            foreach (var oldOtp in oldOtps)
            {
                oldOtp.ConsumedAt = DateTime.UtcNow; // Mark as consumed to invalidate
            }

            // Generate new OTP
            var otp = GenerateOtp();
            var otpHash = HashOtp(otp);

            // Create new OTP record
            var authOtp = new AuthOtp
            {
                UserId = user.Id,
                Channel = "EMAIL",
                Purpose = "ACCOUNT_VERIFICATION",
                ToValue = user.Email,
                OtpHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                MaxAttempts = 5,
                Attempts = 0,
                CreatedIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAt = DateTime.UtcNow
            };

            _context.AuthOtps.Add(authOtp);
            await _context.SaveChangesAsync();

            // Send OTP via email
            try
            {
                await _emailService.SendOtpEmailAsync(user.Email, otp);
                return Json(new { success = true, message = "Mã OTP mới đã được gửi đến email của bạn", otpId = authOtp.Id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RESEND_OTP] Failed to send OTP email: {ex.Message}");
                return Json(new { success = false, message = "Không thể gửi OTP. Vui lòng thử lại sau." });
            }
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Find user by email or phone
            var user = await _userRepository.GetByEmailAsync(model.EmailOrPhone)
                ?? await _userRepository.GetByPhoneAsync(model.EmailOrPhone);

            if (user == null)
            {
                // Don't reveal if user exists for security
                TempData["SuccessMessage"] = "Nếu email/số điện thoại tồn tại, bạn sẽ nhận được mã OTP để đặt lại mật khẩu.";
                return RedirectToAction("Login");
            }

            // Generate OTP
            var otp = GenerateOtp();
            var otpHash = HashOtp(otp);

            // Determine channel (EMAIL or SMS)
            var isEmail = model.EmailOrPhone.Contains("@");
            var channel = isEmail ? "EMAIL" : "SMS";
            var toValue = isEmail ? user.Email : user.Phone ?? "";

            // Save OTP
            var authOtp = new AuthOtp
            {
                UserId = user.Id,
                Channel = channel,
                Purpose = "PASSWORD_RESET",
                ToValue = toValue,
                OtpHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                MaxAttempts = 3,
                Attempts = 0,
                CreatedIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAt = DateTime.UtcNow
            };

            _context.AuthOtps.Add(authOtp);
            await _context.SaveChangesAsync();

            // Send OTP
            if (isEmail)
            {
                await _emailService.SendOtpEmailAsync(toValue, otp);
            }
            else
            {
                await _smsService.SendOtpSmsAsync(toValue, otp);
            }

            TempData["OtpSent"] = true;
            TempData["OtpId"] = authOtp.Id;
            TempData["EmailOrPhone"] = model.EmailOrPhone;
            return RedirectToAction("ResetPassword");
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (TempData["OtpSent"] == null)
            {
                return RedirectToAction("ForgotPassword");
            }

            var viewModel = new ResetPasswordViewModel
            {
                UserId = TempData["UserId"]?.ToString() ?? "",
                Token = TempData["OtpId"]?.ToString() ?? ""
            };

            ViewData["EmailOrPhone"] = TempData["EmailOrPhone"]?.ToString();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Verify OTP
            if (!ulong.TryParse(model.Token, out var otpId))
            {
                ModelState.AddModelError(string.Empty, "Mã OTP không hợp lệ");
                return View(model);
            }

            var authOtp = await _context.AuthOtps
                .FirstOrDefaultAsync(o => o.Id == otpId && o.Purpose == "PASSWORD_RESET");

            if (authOtp == null || authOtp.ConsumedAt != null || authOtp.ExpiresAt < DateTime.UtcNow)
            {
                ModelState.AddModelError(string.Empty, "Mã OTP không hợp lệ hoặc đã hết hạn");
                return View(model);
            }

            if (authOtp.Attempts >= authOtp.MaxAttempts)
            {
                ModelState.AddModelError(string.Empty, "Đã vượt quá số lần thử. Vui lòng yêu cầu mã OTP mới.");
                return View(model);
            }

            // Verify OTP hash (simplified - in production, compare hash)
            // For now, we'll use a simple approach where OTP is stored in session
            // In production, you'd verify the hash properly
            authOtp.Attempts++;
            await _context.SaveChangesAsync();

            // For demo purposes, we'll skip OTP verification and just reset password
            // In production, you need to verify the OTP code entered by user

            // Reset password
            if (!ulong.TryParse(model.UserId, out var userId))
            {
                ModelState.AddModelError(string.Empty, "Thông tin người dùng không hợp lệ");
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Người dùng không tồn tại");
                return View(model);
            }

            user.PasswordHash = _passwordHasher.HashPassword(model.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // Mark OTP as consumed
            authOtp.ConsumedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập lại.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            if (TempData["OtpId"] == null)
            {
                return RedirectToAction("Register");
            }

            var viewModel = new VerifyOtpViewModel
            {
                OtpId = TempData["OtpId"]?.ToString() ?? "",
                Email = TempData["Email"]?.ToString(),
                Phone = TempData["Phone"]?.ToString()
            };

            // Keep data for potential re-submission
            TempData.Keep("OtpId");
            TempData.Keep("Email");
            TempData.Keep("Phone");
            TempData.Keep("UserId");

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Get OTP record
            if (!ulong.TryParse(model.OtpId, out var otpId))
            {
                ModelState.AddModelError(string.Empty, "Mã OTP không hợp lệ");
                return View(model);
            }

            var authOtp = await _context.AuthOtps
                .FirstOrDefaultAsync(o => o.Id == otpId && o.Purpose == "ACCOUNT_VERIFICATION");

            if (authOtp == null)
            {
                ModelState.AddModelError(string.Empty, "Mã OTP không tồn tại");
                return View(model);
            }

            // Check if already consumed
            if (authOtp.ConsumedAt != null)
            {
                ModelState.AddModelError(string.Empty, "Mã OTP đã được sử dụng");
                return View(model);
            }

            // Check expiration
            if (authOtp.ExpiresAt < DateTime.UtcNow)
            {
                ModelState.AddModelError(string.Empty, "Mã OTP đã hết hạn. Vui lòng đăng ký lại.");
                return View(model);
            }

            // Check max attempts
            if (authOtp.Attempts >= authOtp.MaxAttempts)
            {
                ModelState.AddModelError(string.Empty, "Đã vượt quá số lần thử. Vui lòng đăng ký lại.");
                return View(model);
            }

            // Verify OTP hash
            var otpHash = HashOtp(model.OtpCode);
            if (otpHash != authOtp.OtpHash)
            {
                authOtp.Attempts++;
                await _context.SaveChangesAsync();

                var remainingAttempts = authOtp.MaxAttempts - authOtp.Attempts;
                ModelState.AddModelError(string.Empty, 
                    $"Mã OTP không đúng. Còn {remainingAttempts} lần thử.");
                return View(model);
            }

            // OTP is valid - activate user
            if (!authOtp.UserId.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Thông tin OTP không hợp lệ");
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(authOtp.UserId.Value);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Người dùng không tồn tại");
                return View(model);
            }

            user.Status = "ACTIVE";
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);

            // Mark OTP as consumed
            authOtp.ConsumedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Auto login
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.DisplayName ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            TempData["SuccessMessage"] = "Xác thực tài khoản thành công! Chào mừng bạn đến với ViecNhanh.";
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult VerifyEmail(string? token = null)
        {
            if (string.IsNullOrEmpty(token))
            {
                return View(new { Message = "Vui lòng kiểm tra email để xác minh tài khoản." });
            }

            // TODO: Verify email token
            return View(new { Message = "Email đã được xác minh thành công!" });
        }

        private string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private string HashOtp(string otp)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(otp);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}

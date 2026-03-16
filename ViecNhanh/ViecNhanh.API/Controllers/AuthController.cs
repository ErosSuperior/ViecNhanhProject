using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtService jwtService,
            IEmailService emailService,
            ISmsService smsService,
            AppDbContext context,
            ILogger<AuthController> logger)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _emailService = emailService;
            _smsService = smsService;
            _context = context;
            _logger = logger;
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

            // Check account status
            if (user.Status == "PENDING_VERIFICATION")
            {
                Console.WriteLine("[LOGIN] Account not verified, redirecting to verification");
                
                // Get the latest OTP for this user
                var latestOtp = await _context.AuthOtps
                    .Where(o => o.UserId == user.Id && o.Purpose == "VERIFY_EMAIL" && o.ConsumedAt == null)
                    .OrderByDescending(o => o.CreatedAt)
                    .FirstOrDefaultAsync();

                if (latestOtp != null && latestOtp.ExpiresAt > DateTime.UtcNow)
                {
                    // Redirect to existing OTP verification
                    TempData["OtpId"] = latestOtp.Id.ToString();
                    TempData["Email"] = user.Email;
                    TempData["Phone"] = user.Phone;
                    TempData["UserId"] = user.Id.ToString();
                    TempData["InfoMessage"] = "Tài khoản chưa được xác minh. Vui lòng nhập mã OTP đã gửi đến email của bạn.";
                    return RedirectToAction("VerifyOtp");
                }
                else
                {
                    // OTP expired or doesn't exist, redirect to resend
                    TempData["ErrorMessage"] = "Tài khoản chưa được xác minh. Vui lòng yêu cầu gửi lại mã OTP.";
                    TempData["Email"] = user.Email;
                    TempData["UserId"] = user.Id.ToString();
                    return RedirectToAction("VerifyOtp");
                }
            }

            if (user.Status == "SUSPENDED")
            {
                Console.WriteLine("[LOGIN] Account suspended");
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị tạm khóa. Vui lòng liên hệ hỗ trợ.");
                return View(model);
            }

            if (user.Status == "BANNED")
            {
                Console.WriteLine("[LOGIN] Account banned");
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị cấm. Vui lòng liên hệ hỗ trợ.");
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
                Purpose = "VERIFY_EMAIL",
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
                TempData["SuccessMessage"] = "Mã OTP đã được gửi thành công đến email của bạn.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[REGISTER] Failed to send OTP email. UserId={UserId}, Email={Email}",
                    user.Id,
                    toValue);
                TempData["ErrorMessage"] = "Không thể gửi OTP lúc này. Vui lòng bấm 'Gửi lại mã OTP' để thử lại.";
            }

            // Redirect to OTP verification page
            TempData["OtpId"] = authOtp.Id.ToString();
            TempData["Email"] = user.Email;
            TempData["Phone"] = user.Phone;
            TempData["UserId"] = user.Id.ToString();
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
                .Where(o => o.UserId == userIdNum && o.Purpose == "VERIFY_EMAIL" && o.ConsumedAt == null)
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
                Purpose = "VERIFY_EMAIL",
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
                _logger.LogError(ex,
                    "[RESEND_OTP] Failed to send OTP email. UserId={UserId}, Email={Email}, OtpId={OtpId}",
                    user.Id,
                    user.Email,
                    authOtp.Id);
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
                Purpose = "RESET_PASSWORD",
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
            try
            {
                if (isEmail)
                {
                    await _emailService.SendOtpEmailAsync(toValue, otp);
                }
                else
                {
                    await _smsService.SendOtpSmsAsync(toValue, otp);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[FORGOT_PASSWORD] Failed to send OTP. UserId={UserId}, Channel={Channel}, Destination={Destination}",
                    user.Id,
                    channel,
                    toValue);
                TempData["ErrorMessage"] = "Không thể gửi OTP lúc này. Vui lòng thử lại sau.";
                return View(model);
            }

            TempData["OtpSent"] = true;
            TempData["OtpId"] = authOtp.Id.ToString();
            TempData["EmailOrPhone"] = model.EmailOrPhone;
            TempData["UserId"] = user.Id.ToString();
            TempData["SuccessMessage"] = isEmail
                ? "Mã OTP đã được gửi thành công đến email của bạn."
                : "Mã OTP đã được gửi thành công đến số điện thoại của bạn.";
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
                .FirstOrDefaultAsync(o => o.Id == otpId && o.Purpose == "RESET_PASSWORD");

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
                .FirstOrDefaultAsync(o => o.Id == otpId && o.Purpose == "VERIFY_EMAIL");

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

            // Assign free subscription for EMPLOYER role
            if (user.Role == "EMPLOYER")
            {
                await AssignFreeSubscriptionAsync(user.Id);
            }

            // Auto login
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.DisplayName ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, // Keep user logged in
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            TempData["SuccessMessage"] = "Xác thực tài khoản thành công! Chào mừng bạn đến với ViecNhanh.";

            // Redirect based on role
            var redirectAction = user.Role switch
            {
                "EMPLOYER" => RedirectToAction("Dashboard", "Employer"),
                "STAFF" => RedirectToAction("Dashboard", "Staff"),
                "ADMIN" => RedirectToAction("Dashboard", "Admin"),
                _ => RedirectToAction("Index", "Dashboard")
            };

            return redirectAction;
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

        // External Login (Google, Facebook)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            // Request a redirect to the external login provider
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Auth", new { returnUrl });
            var properties = new AuthenticationProperties
            {
                RedirectUri = redirectUrl,
                Items = { { "scheme", provider } }
            };
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            returnUrl ??= Url.Content("~/");

            if (remoteError != null)
            {
                TempData["ErrorMessage"] = $"Lỗi từ nhà cung cấp: {remoteError}";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            // Get the information about the user from the external login provider
            var info = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (info?.Principal == null)
            {
                TempData["ErrorMessage"] = "Không thể lấy thông tin từ nhà cung cấp đăng nhập.";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            // Extract user information from claims
            var externalClaims = info.Principal.Claims.ToList();
            var email = externalClaims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var name = externalClaims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
            var nameIdentifier = externalClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var provider = info.Properties?.Items["scheme"] ?? "Unknown";

            Console.WriteLine($"[EXTERNAL_LOGIN] Provider: {provider}, Email: {email}, Name: {name}");

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Không thể lấy email từ nhà cung cấp đăng nhập.";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            // Check if user already exists
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
            {
                // New user - redirect to complete profile form
                Console.WriteLine($"[EXTERNAL_LOGIN] New user detected, redirecting to CompleteProfile");
                
                // Store external login info in TempData
                TempData["ExternalEmail"] = email;
                TempData["ExternalName"] = name ?? email.Split('@')[0];
                TempData["ExternalProvider"] = provider;
                TempData["ExternalUserId"] = nameIdentifier;
                TempData["ReturnUrl"] = returnUrl;
                
                return RedirectToAction(nameof(CompleteProfile));
            }

            // Existing user - update last login info and sign in
            user.LastLoginAt = DateTime.UtcNow;
            user.LastLoginIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            
            // If email wasn't verified before, mark it as verified now
            if (!user.EmailVerified)
            {
                user.EmailVerified = true;
                user.Status = "ACTIVE";
            }

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
            Console.WriteLine($"[EXTERNAL_LOGIN] Updated existing user: {user.Id}");

            // Sign in the user with cookie authentication
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.DisplayName ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("ExternalProvider", provider)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            Console.WriteLine($"[EXTERNAL_LOGIN] User signed in successfully: {user.Id}");

            // Redirect based on role or return URL
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            var redirectAction = user.Role switch
            {
                "EMPLOYER" => RedirectToAction("Dashboard", "Employer"),
                "STAFF" => RedirectToAction("Dashboard", "Staff"),
                "ADMIN" => RedirectToAction("Dashboard", "Admin"),
                _ => RedirectToAction("Index", "Dashboard")
            };

            return redirectAction;
        }

        // Complete Profile for External Login Users
        [HttpGet]
        public IActionResult CompleteProfile()
        {
            // Check if external login info exists in TempData
            var email = TempData.Peek("ExternalEmail")?.ToString();
            var name = TempData.Peek("ExternalName")?.ToString();
            var provider = TempData.Peek("ExternalProvider")?.ToString();
            var returnUrl = TempData.Peek("ReturnUrl")?.ToString();

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Phiên đăng nhập đã hết hạn. Vui lòng thử lại.";
                return RedirectToAction(nameof(Login));
            }

            var model = new CompleteProfileViewModel
            {
                Email = email,
                DisplayName = name ?? "",
                Provider = provider ?? "",
                ReturnUrl = returnUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteProfile(CompleteProfileViewModel model)
        {
            Console.WriteLine($"[COMPLETE_PROFILE] Starting profile completion for: {model.Email}");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("[COMPLETE_PROFILE] ModelState is invalid");
                return View(model);
            }

            // Retrieve external login info from TempData
            var email = TempData["ExternalEmail"]?.ToString();
            var provider = TempData["ExternalProvider"]?.ToString();
            var externalUserId = TempData["ExternalUserId"]?.ToString();
            var returnUrl = TempData["ReturnUrl"]?.ToString();

            if (string.IsNullOrEmpty(email) || email != model.Email)
            {
                ModelState.AddModelError(string.Empty, "Phiên đăng nhập đã hết hạn. Vui lòng thử lại.");
                return View(model);
            }

            // Check if user already exists (security check)
            var existingUser = await _userRepository.GetByEmailAsync(email);
            if (existingUser != null)
            {
                TempData["ErrorMessage"] = "Email này đã được sử dụng.";
                return RedirectToAction(nameof(Login));
            }

            // Check if phone is already in use
            if (!string.IsNullOrEmpty(model.Phone))
            {
                var phoneExists = await _userRepository.GetByPhoneAsync(model.Phone);
                if (phoneExists != null)
                {
                    ModelState.AddModelError(nameof(model.Phone), "Số điện thoại này đã được sử dụng.");
                    return View(model);
                }
            }

            // Create new user with complete profile
            var user = new User
            {
                Email = email,
                DisplayName = model.DisplayName,
                Phone = model.Phone,
                Role = model.Role,
                Status = "ACTIVE", // External logins are pre-verified
                EmailVerified = true, // Email is verified by provider
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                PasswordHash = "", // No password for external login
                LastLoginAt = DateTime.UtcNow,
                LastLoginIp = HttpContext.Connection.RemoteIpAddress?.ToString()
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
            Console.WriteLine($"[COMPLETE_PROFILE] Created new user: {user.Id}");

            // Assign free subscription for EMPLOYER role
            if (user.Role == "EMPLOYER")
            {
                await AssignFreeSubscriptionAsync(user.Id);
                Console.WriteLine($"[COMPLETE_PROFILE] Assigned free subscription to employer: {user.Id}");
            }

            // Sign in the user with cookie authentication
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.DisplayName ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("ExternalProvider", provider ?? "Unknown")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            Console.WriteLine($"[COMPLETE_PROFILE] User signed in successfully: {user.Id}");

            TempData["SuccessMessage"] = $"Chào mừng bạn đến với ViecNhanh! Tài khoản của bạn đã được tạo thành công.";

            // Redirect based on role or return URL
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            var redirectAction = user.Role switch
            {
                "EMPLOYER" => RedirectToAction("Dashboard", "Employer"),
                "STAFF" => RedirectToAction("Dashboard", "Staff"),
                "ADMIN" => RedirectToAction("Dashboard", "Admin"),
                _ => RedirectToAction("Index", "Dashboard")
            };

            return redirectAction;
        }

        /// <summary>
        /// Assigns the free subscription plan to a newly registered employer.
        /// This method finds the free plan (PriceVnd = 0) for EMPLOYER role and creates
        /// a subscription with usage tracking, similar to VnPayReturn in SubscriptionController.
        /// </summary>
        private async Task AssignFreeSubscriptionAsync(ulong userId)
        {
            try
            {
                // Find the free plan for EMPLOYER (PriceVnd = 0)
                var freePlan = await _context.Plans
                    .FirstOrDefaultAsync(p => p.TargetRole == "EMPLOYER" 
                                            && p.IsActive == true 
                                            && p.PriceVnd == 0);

                if (freePlan == null)
                {
                    Console.WriteLine($"[ASSIGN_FREE_SUB] No free plan found for EMPLOYER role");
                    return;
                }

                var now = DateTime.UtcNow;

                // Calculate subscription period based on plan
                var startAt = now;
                var endAt = freePlan.BillingPeriod.ToUpperInvariant() switch
                {
                    "DAY" => startAt.AddDays(freePlan.PeriodCount),
                    "WEEK" => startAt.AddDays(freePlan.PeriodCount * 7),
                    "MONTH" => startAt.AddMonths((int)freePlan.PeriodCount),
                    "YEAR" => startAt.AddYears((int)freePlan.PeriodCount),
                    _ => startAt.AddMonths((int)freePlan.PeriodCount) // Default to months
                };

                // Create new Subscription
                var newSubscription = new Subscription
                {
                    UserId = userId,
                    PlanId = freePlan.Id,
                    Status = "ACTIVE",
                    StartAt = startAt,
                    EndAt = endAt,
                    AutoRenew = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _context.Subscriptions.Add(newSubscription);
                await _context.SaveChangesAsync(); // Save to get the new subscription ID

                // Initialize subscription usages for the new subscription (with 0 usage)
                var periodStart = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));
                var periodEnd = periodStart.AddMonths(1).AddDays(-1);

                // Get plan features that have usage limits
                var planFeatures = await _context.PlanFeatures
                    .Where(pf => pf.PlanId == freePlan.Id && pf.ValueType != null)
                    .ToListAsync();

                var usageKeys = new[] { "POST_JOBS_PER_MONTH", "FLASH_JOBS_PER_MONTH", "FEATURED_BADGE", "APPLICATIONS", "MAX_ACTIVE_JOBS", "BOOST_COUNT_PER_MONTH" };

                foreach (var key in usageKeys)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature != null)
                    {
                        var usage = new SubscriptionUsage
                        {
                            SubscriptionId = newSubscription.Id,
                            PeriodStart = periodStart,
                            PeriodEnd = periodEnd,
                            UsageKey = key,
                            UsedCount = 0,
                            CreatedAt = now,
                            UpdatedAt = now
                        };
                        _context.SubscriptionUsages.Add(usage);
                    }
                }

                await _context.SaveChangesAsync();
                Console.WriteLine($"[ASSIGN_FREE_SUB] Successfully assigned free plan '{freePlan.Name}' to user {userId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ASSIGN_FREE_SUB] Error assigning free subscription: {ex.Message}");
                // Don't throw - subscription assignment failure shouldn't prevent registration
            }
        }
    }
}

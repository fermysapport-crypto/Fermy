using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Fermy_BackEnd.Helpers;
using System.Security.Claims;
namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IConfiguration _config;
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<AuthController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IStringLocalizer<AuthController> _localizer;
        private readonly GenerateToken _tokenGenerator;
        private readonly Email _Email;
        private readonly GenerateIdentificationNumber _GenerateIdentificationNumber;

        public AuthController(
            DbEntity context,
            IConfiguration config,
            IOptions<EmailSettings> emailSettings,
            ILogger<AuthController> logger,
            IHttpClientFactory httpClientFactory,
            IStringLocalizer<AuthController> localizer,
             GenerateToken tokenGenerator,
             Email email,
             GenerateIdentificationNumber generateIdentificationNumber)
        {
            _context = context;
            _config = config;
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _localizer = localizer;
            _tokenGenerator = tokenGenerator;
            _Email = email;
            _GenerateIdentificationNumber = generateIdentificationNumber;
        }

        // ================================
        // Register
        // ================================

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Invalid data."]
                });

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return Conflict(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Email already registered."]
                });

            var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (defaultRole == null)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Default user role not found."]
                });

            var user = new User
            {
                Id = Guid.NewGuid(),
                IdentificationNumber = await _GenerateIdentificationNumber.IdentificationNumber(),
                Name = dto.Name,
                JobTitle = dto.JobTitle,
                Email = dto.Email,
                Address = dto.Address,
                Phone = dto.Phone,
                Image = dto.Image,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role_Id = defaultRole.Id,
                IsEmailConfirmed = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await _Email.SendVerificationEmailAsync(user);

            return Ok(new
            {
                signal = true,
                data = new
                {
                    user.Id,
                    user.IdentificationNumber,
                    user.Name,
                    user.Email
                },
                message = _localizer["Registration successful. Verification email sent."]
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LogInDto dto)
        {
            var user = await _context.Users
                                     .Include(u => u.Role)
                                     .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Invalid email or password."]
                });

            if (!user.IsEmailConfirmed)
                return Unauthorized(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Please verify your email first."]
                });

            TimeSpan tokenLifetime = dto.RememberMe ? TimeSpan.FromDays(10) : TimeSpan.FromDays(1);
            var expiresAt = DateTime.UtcNow.Add(tokenLifetime);
            var token = _tokenGenerator.GenerateJwtToken(user, expiresAt);

            var oldTokens = _context.Tokens.Where(t => t.UserId == user.Id);
            _context.Tokens.RemoveRange(oldTokens);

            _context.Tokens.Add(new Token
            {
                UserId = user.Id,
                TokenValue = token,
                TokenType = "Access",
                ExpiryDate = expiresAt
            });

            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = new { token, expiresAt },
                message = _localizer["Login successful."]
            });
        }
        [HttpGet("test-claims")]
        public IActionResult TestClaims()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var name = User.Identity?.Name;
            return Ok(new { userId, name, claims = User.Claims.Select(c => new { c.Type, c.Value }) });
        }
        [HttpGet("jwt-check")]
        [Authorize]
        public IActionResult JwtCheck()
        {
            return Ok(User.Claims.Select(c => new { c.Type, c.Value }));
        }
        [HttpGet("jwt-test")]
        [Authorize]
        public IActionResult JwtTest()
        {
            return Ok(User.Claims.Select(c => new { c.Type, c.Value }));
        }

        // ================================
        // Logout
        // ================================
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutDto dto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                    return Unauthorized(new
                    {
                        signal = false,
                        data = (object)null,
                        message = _localizer["User not authenticated."]
                    });

                var userId = Guid.Parse(userIdClaim.Value);
                var tokensToDelete = await _context.Tokens
                    .Where(t => t.UserId == userId && t.TokenValue == dto.AccessToken)
                    .ToListAsync();

                if (!tokensToDelete.Any())
                    return NotFound(new
                    {
                        signal = false,
                        data = (object)null,
                        message = _localizer["Token not found or already removed."]
                    });

                _context.Tokens.RemoveRange(tokensToDelete);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    signal = true,
                    data = (object)null,
                    message = _localizer["Logged out successfully."]
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Error during logout."]
                });
            }
        }

        // ================================
        // Verify Email
        // ================================
        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail(Guid userId, string token)
        {
            token = Uri.UnescapeDataString(token);

            var storedToken = await _context.Tokens.FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.TokenType == "EmailVerification" &&
                t.TokenValue == token &&
                !t.IsRevoked);

            if (storedToken == null || storedToken.ExpiryDate < DateTime.UtcNow)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Invalid or expired verification token."]
                });

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["User not found."]
                });

            user.IsEmailConfirmed = true;
            _context.Tokens.Remove(storedToken);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = user,
                message = _localizer["Email verified successfully."]
            });
        }

        // ================================
        // Forgot Password
        // ================================
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["No account found with this email."]
                });

            var resetToken = _tokenGenerator.GenerateRefreshToken();
            var expiry = DateTime.UtcNow.AddMinutes(30);

            _context.Tokens.Add(new Token
            {
                UserId = user.Id,
                TokenValue = resetToken,
                TokenType = "PasswordReset",
                ExpiryDate = expiry
            });
            await _context.SaveChangesAsync();

            var resetLink = $"https://Fermy_BackEnd-legal-ai.netlify.app/#/reset_password?userId={user.Id}&token={Uri.EscapeDataString(resetToken)}";
            await _Email.SendEmailAsync(user.Email, "Reset your password",
                $"Click <a href='{resetLink}'>here</a> to reset your password. This link expires in 30 minutes.");

            return Ok(new
            {
                signal = true,
                data = (object)null,
                message = _localizer["Password reset email sent."]
            });
        }

        // ================================
        // Reset Password
        // ================================
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var storedToken = await _context.Tokens.FirstOrDefaultAsync(t =>
                t.UserId == dto.UserId && t.TokenType == "PasswordReset" && t.TokenValue == dto.Token && !t.IsRevoked);

            if (storedToken == null || storedToken.ExpiryDate < DateTime.UtcNow)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Invalid or expired token."]
                });

            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["User not found."]
                });

            user.PasswordHash = PasswordHasher.HashPassword(dto.NewPassword);
            storedToken.IsRevoked = true;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = (object)null,
                message = _localizer["Password reset successful."]
            });
        }

    }
}

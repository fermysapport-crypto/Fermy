using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Helpers;
using Fermy_BackEnd.Models.Data;
using Fermy_BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Numerics;
using System.Security.Claims;
namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly ILogger<AuthController> _logger;
        private readonly IStringLocalizer<AuthController> _localizer;
        private readonly GenerateToken _tokenGenerator;
        private readonly Email _Email;
        private readonly GenerateIdentificationNumber _GenerateIdentificationNumber;
        private readonly ActivityLogger _activityLogger;

        public AuthController(
            DbEntity context,
            ILogger<AuthController> logger,
            IStringLocalizer<AuthController> localizer,
             GenerateToken tokenGenerator,
             Email email,
             GenerateIdentificationNumber generateIdentificationNumber,
             ActivityLogger activityLogger)
        {
            _context = context;
            _logger = logger;
            _localizer = localizer;
            _tokenGenerator = tokenGenerator;
            _Email = email;
            _GenerateIdentificationNumber = generateIdentificationNumber;
            _activityLogger = activityLogger;
        }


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

            var defaultPlan = await _context.Plans.FirstOrDefaultAsync(p => p.IsDefault == true && p.Type == "User");
            if (defaultPlan == null)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Default user plan not found."]
                });

            var user = new User
            {
                Id = Guid.NewGuid(),
                IdentificationNumber = await _GenerateIdentificationNumber.IdentificationNumber(),
                Name = dto.Name,
                JobTitle = dto.JobTitle,
                Email = dto.Email.ToLower(),
                Address = dto.Address,
                Phone = dto.Phone,
                Image = dto.Image,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role_Id = defaultRole.Id,
                IsEmailConfirmed = true,
                PlanStartDate = DateTime.UtcNow,
                PlanEndDate = DateTime.UtcNow.AddDays(defaultPlan.DurationInDays),
                PlanId = defaultPlan.Id
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await _Email.SendVerificationEmailAsync(user);
            await _activityLogger.LogAsync(
                ActivityEventType.Register,
                userId: user.Id,
                detailsObj: new { user.Email, user.Name }
            );


            return Ok(new
            {
                signal = true,
                data = new
                {
                    user
                },
                /*Verification email sent.*/
                message = _localizer["Registration successful."]
            });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LogInDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Role).ThenInclude(r => r.Permissions)
                .Include(u => u.ServiceProvider)
                .Include(u => u.Plan).ThenInclude(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature).ThenInclude(f => f.Permissions)
                .Include(u => u.Company).ThenInclude(c => c.Users)
                .Include(u => u.Company).ThenInclude(c => c.Plan).ThenInclude(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature).ThenInclude(f => f.Permissions)
                .FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());

            if (user == null || !PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized(new
                {
                    signal = false,
                    data = (object)null,
                    message = "Invalid email or password."
                });

            if (!user.IsEmailConfirmed)
                return Unauthorized(new
                {
                    signal = false,
                    data = (object)null,
                    message = "Please verify your email first."
                });

            // Token lifespan
            TimeSpan tokenLifetime = dto.RememberMe ? TimeSpan.FromDays(10) : TimeSpan.FromDays(1);
            var expiresAt = DateTime.UtcNow.Add(tokenLifetime);
            var token = _tokenGenerator.GenerateJwtToken(user, expiresAt);

            // Remove old tokens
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

            var dtoResponse = new UserDto
            {
                IdentificationNumber = user.IdentificationNumber,
                Name = user.Name,
                Image = user.Image,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,

                Role = user.Role != null ? new RoleDto
                {
                    Id = user.Role.Id,
                    Name = user.Role.Name,
                    Description = user.Role.Description,
                    Permissions = user.Role.Permissions.Select(p => new PermissionDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description
                    }).ToList()
                } : null,

                Plan = user.Plan != null ? new UserPlanDto
                {
                    Id = user.Plan.Id,
                    Name = user.Plan.Name,
                    Description = user.Plan.Description,

                    Features = user.Plan.PlanFeatures.Select(f => new UserPlanFeatureDto
                    {
                        FeatureId = f.FeatureId,
                        FeatureName = f.Feature.Name,
                        FeatureDescription = f.Feature.Description
                    }).ToList()
                } : null,

                Company = user.Company != null ? new UserCompanyDto
                {
                    Id = user.Company.Id,
                    Name = user.Company.Name,
                    Logo = user.Company.Logo,

                    Plan = user.Company.Plan != null ? new UserPlanDto
                    {
                        Id = user.Company.Plan.Id,
                        Name = user.Company.Plan.Name,
                        Description = user.Company.Plan.Description,

                        Features = user.Company.Plan.PlanFeatures.Select(f => new UserPlanFeatureDto
                        {
                            FeatureId = f.FeatureId,
                            FeatureName = f.Feature.Name,
                            FeatureDescription = f.Feature.Description
                        }).ToList()

                    } : null,

                    Users = user.Company.Users.Select(u => new UserBasicDto
                    {
                        Id = u.Id,
                        Name = u.Name
                    }).ToList()

                } : null
            };

            return Ok(new
            {
                signal = true,
                message = "Login successful.",
                data = new
                {
                    token,
                    expiresAt,
                    user = dtoResponse
                }
            });
        }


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

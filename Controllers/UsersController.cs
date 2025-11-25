using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Helpers;
using Fermy_BackEnd.Models.Data;
using Fermy_BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using ServiceProvider = Fermy_BackEnd.Models.Data.ServiceProvider;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly GenerateIdentificationNumber _GenerateIdentificationNumber;
        private readonly ActivityLogger _activityLogger;
        private readonly NotificationService _notification;
        private readonly IStringLocalizer<UsersController> _localizer;

        public UsersController(DbEntity context,IStringLocalizer<UsersController> localizer,ActivityLogger activityLogger,NotificationService notification , GenerateIdentificationNumber generateIdentificationNumber)
        {
            _context = context;
            _GenerateIdentificationNumber = generateIdentificationNumber;
            _activityLogger = activityLogger;
            _localizer = localizer;
            _notification = notification;
        }



        [HttpPost("AddUser")]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Signal = false, Message = "Invalid input data", Data = (object)null });

            var defaultPlan = await _context.Plans.FirstOrDefaultAsync(p => p.IsDefault == true);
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
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash),
                IdentificationNumber = await _GenerateIdentificationNumber.IdentificationNumber(),
                Name = dto.Name,
                JobTitle = dto.JobTitle,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Image = dto.Image,
                IsEmailConfirmed = false,
                PlanId = defaultPlan.Id,
                PlanStartDate = DateTime.UtcNow,
                PlanEndDate = DateTime.UtcNow.AddDays(defaultPlan.DurationInDays),
            };

            Role role = null;
            if (dto.RoleId != null)
            {
                role = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Id == dto.RoleId);
                    
            }
            else
            {
                role = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Name == "User");
            }
            if (role == null)
                return BadRequest(new { Signal = false, Message = "Invalid RoleId", Data = (object)null });

            user.Role = role;
            user.Role_Id = role.Id;

            if (dto.ServiceProvider != null)
            {
                user.ServiceProvider = new ServiceProvider
                {
                    Id = Guid.NewGuid(),
                    BarNumber = dto.ServiceProvider.BarNumber,
                    License = dto.ServiceProvider.License,
                    ExperienceYears = dto.ServiceProvider.ExperienceYears,
                    Services = dto.ServiceProvider.Services,
                    Specializations = dto.ServiceProvider.Specializations,
                    IsActivated = dto.ServiceProvider.IsActivated
                };
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { Signal = true, Message = "User created successfully and assign defult plan", Data = new { user.Id, user.Name, user.Email } });
        }

        [HttpPut("UpdateUser/{id:guid}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Signal = false, Message = "Invalid input data", Data = (object)null });

            var user = await _context.Users
                .Include(u => u.ServiceProvider)
                .Include(u => u.Role).ThenInclude(r => r.Permissions)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            if (dto.Name != null)
                user.Name = dto.Name;

            if (dto.Email != null)
                user.Email = dto.Email;

            if (dto.Phone != null)
                user.Phone = dto.Phone;

            if (dto.Address != null)
                user.Address = dto.Address;

            if (dto.Image != null)
                user.Image = dto.Image;

            if (dto.JobTitle != null)
                user.JobTitle = dto.JobTitle;

            
            Role role = null;

            if (dto.RoleId != null)
            {
                role = await _context.Roles
                    .Include(r => r.Permissions)
                    .FirstOrDefaultAsync(r => r.Id == dto.RoleId);

            }
            else
            {
                role = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Name == "User");
            }
            if (role == null)
                return BadRequest(new { Signal = false, Message = "Invalid RoleId", Data = (object)null });
                
            user.Role = role;
            user.Role_Id = role.Id;
            
            if (dto.ServiceProvider != null)
            {
                if (user.ServiceProvider == null)
                {
                    user.ServiceProvider = new ServiceProvider
                    {
                        Id = Guid.NewGuid(),
                        BarNumber = dto.ServiceProvider.BarNumber,
                        License = dto.ServiceProvider.License,
                        ExperienceYears = dto.ServiceProvider.ExperienceYears,
                        Services = dto.ServiceProvider.Services,
                        Specializations = dto.ServiceProvider.Specializations,
                        IsActivated = dto.ServiceProvider.IsActivated
                    };
                }
                else
                {
                    if (dto.ServiceProvider.BarNumber != null)
                        user.ServiceProvider.BarNumber = dto.ServiceProvider.BarNumber;

                    if (dto.ServiceProvider.License != null)
                        user.ServiceProvider.License = dto.ServiceProvider.License;

                    if (dto.ServiceProvider.ExperienceYears != null)
                        user.ServiceProvider.ExperienceYears = dto.ServiceProvider.ExperienceYears;

                    if (dto.ServiceProvider.Services != null)
                        user.ServiceProvider.Services = dto.ServiceProvider.Services;

                    if (dto.ServiceProvider.Specializations != null)
                        user.ServiceProvider.Specializations = dto.ServiceProvider.Specializations;

                    if (dto.ServiceProvider.IsActivated != null)
                        user.ServiceProvider.IsActivated = dto.ServiceProvider.IsActivated;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = "User updated successfully",
                Data = new { user.Id, user.Name }
            });
        }

        [HttpGet("dashboard/GetUserById/{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role).ThenInclude(r => r.Permissions)
                .Include(u => u.ServiceProvider)
                .Include(u => u.Conversations).ThenInclude(c => c.Messages)
                .Include(u => u.Plan).ThenInclude(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature).ThenInclude(f => f.Permissions)
                .Include(u => u.Company).ThenInclude(c => c.Users)
                .Include(u => u.Company).ThenInclude(c => c.Plan).ThenInclude(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature).ThenInclude(f => f.Permissions)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found" });

            var dto = new UserDto
            {
                Id = user.Id,
                IdentificationNumber = user.IdentificationNumber,
                Name = user.Name,
                Image = user.Image,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                IsEmailConfirmed = user.IsEmailConfirmed,

                Role = user.Role != null ? new RoleDto
                {
                    Id = user.Role.Id,
                    Name = user.Role.Name,
                    Description = user.Role.Description,
                    CreatedAt = user.Role.CreatedAt,
                    Permissions = user.Role.Permissions.Select(p => new PermissionDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Endpoint = p.Endpoint,
                        Method = p.Method,
                        Description = p.Description
                    }).ToList()
                } : null,

                Plan = user.Plan != null ? new UserPlanDto
                {
                    Id = user.Plan.Id,
                    Name = user.Plan.Name,
                    Description = user.Plan.Description,
                    Price = user.Plan.Price,
                    DurationInDays = user.Plan.DurationInDays,
                    IsDefault = user.Plan.IsDefault,

                    Features = user.Plan.PlanFeatures.Select(f => new UserPlanFeatureDto
                    {
                        FeatureId = f.FeatureId,
                        FeatureName = f.Feature.Name,
                        FeatureDescription = f.Feature.Description,
                        UsageWindowInDays = f.UsageWindowInDays,
                        UsageLimit = f.UsageLimit
                    }).ToList()
                } : null,

                Company = user.Company != null ? new UserCompanyDto
                {
                    Id = user.Company.Id,
                    Name = user.Company.Name,
                    Logo = user.Company.Logo,
                    Address = user.Company.Address,

                    Plan = user.Company.Plan != null ? new UserPlanDto
                    {
                        Id = user.Company.Plan.Id,
                        Name = user.Company.Plan.Name,
                        Description = user.Company.Plan.Description,
                        Price = user.Company.Plan.Price,
                        DurationInDays = user.Company.Plan.DurationInDays,
                        IsDefault = user.Company.Plan.IsDefault,

                        Features = user.Company.Plan.PlanFeatures.Select(f => new UserPlanFeatureDto
                        {
                            FeatureId = f.FeatureId,
                            FeatureName = f.Feature.Name,
                            FeatureDescription = f.Feature.Description,
                            UsageWindowInDays = f.UsageWindowInDays,
                            UsageLimit = f.UsageLimit
                        }).ToList()

                    } : null,

                    Users = user.Company.Users.Select(u => new UserBasicDto
                    {
                        Id = u.Id,
                        Name = u.Name
                    }).ToList()

                } : null,

                Conversations = user.Conversations.Select(c => new ConversationDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    CreatedAt = c.CreatedAt,
                    Messages = c.Messages.Select(m => new MessageDto
                    {
                        Id = m.Id,
                        Role = m.Role,
                        Content = m.Content,
                        CreatedAt = m.CreatedAt
                    }).ToList()
                }).ToList()
            };

            return Ok(new { Signal = true, Message = "User fetched successfully", Data = dto });
        }

        [HttpGet("dashboard/GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.ServiceProvider)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    IdentificationNumber = u.IdentificationNumber,
                    Name = u.Name,
                    Email = u.Email,

                    Role = new RoleDto
                    {
                        Id = u.Role.Id,
                        Name = u.Role.Name
                    },

                    ServiceProvider = u.ServiceProvider == null ? null : new ServiceProviderDto
                    {
                        Id = u.ServiceProvider.Id,
                        BarNumber = u.ServiceProvider.BarNumber,
                        License = u.ServiceProvider.License,
                        ExperienceYears = u.ServiceProvider.ExperienceYears,
                        Services = u.ServiceProvider.Services,
                        Specializations = u.ServiceProvider.Specializations,
                        IsActivated = u.ServiceProvider.IsActivated
                    }
                })
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Users fetched successfully",
                Data = users
            });
        }

        [HttpDelete("DeleteUser/{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.ServiceProvider)
                .Include(u => u.Role).ThenInclude(r => r.Permissions)
                .Include(u => u.Company).ThenInclude(c => c.Users)
                .Include(u => u.Conversations).ThenInclude(c => c.Messages)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            var usersToDelete = new List<User>();

            if (user.Company != null && user.IsOwner)
            {
                var company = user.Company;

                usersToDelete.Add(user);

                var subUsers = company.Users.Where(u => !u.IsOwner).ToList();
                usersToDelete.AddRange(subUsers);

                foreach (var u in usersToDelete)
                {
                    if (u.ServiceProvider != null)
                        _context.ServiceProviders.Remove(u.ServiceProvider);
                }

                foreach (var u in usersToDelete)
                {
                    if (u.Role != null)
                    {
                        bool roleUsedElsewhere = await _context.Users.AnyAsync(x =>
                            x.Id != u.Id && x.Role.Id == u.Role.Id);

                        if (!roleUsedElsewhere)
                            _context.Roles.Remove(u.Role);
                    }
                }

                foreach (var u in usersToDelete)
                {
                    var conversations = await _context.Conversations
                        .Include(c => c.Messages)
                        .Where(c => c.User_Id == u.Id)
                        .ToListAsync();

                    foreach (var conv in conversations)
                        _context.Messages.RemoveRange(conv.Messages);

                    _context.Conversations.RemoveRange(conversations);
                }

                _context.Companies.Remove(company);
            }
            else
            {
                usersToDelete.Add(user);

                if (user.ServiceProvider != null)
                    _context.ServiceProviders.Remove(user.ServiceProvider);

                if (user.Role != null)
                {
                    bool usedElsewhere = await _context.Users.AnyAsync(x =>
                        x.Id != user.Id && x.Role.Id == user.Role.Id);

                    if (!usedElsewhere)
                        _context.Roles.Remove(user.Role);
                }

                if (user.Conversations != null)
                {
                    foreach (var conv in user.Conversations)
                    {
                        if (conv.Messages != null)
                            _context.Messages.RemoveRange(conv.Messages);
                    }
                    _context.Conversations.RemoveRange(user.Conversations);
                }
            }

            _context.Users.RemoveRange(usersToDelete);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = "User(s), roles, service providers, conversations, and company deleted successfully",
                Data = (object)null
            });
        }


        [HttpPost("RequestServiceProvider")]
        public async Task<IActionResult> RequestServiceProvider([FromBody] InputServiceProviderDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized(new { Signal = false, Message = "User not authenticated", Data = (object)null });

            var userId = Guid.Parse(userIdClaim);

            bool alreadyExists = await _context.ServiceProviders.AnyAsync(sp => sp.UserId == userId);
            if (alreadyExists)
                return BadRequest(new { Signal = false, Message = "You already have a pending request", Data = (object)null });

            var request = new ServiceProvider
            {
                UserId = userId,
                License = dto.License,
                ExperienceYears = dto.ExperienceYears,
                Services = dto.Services,
                BarNumber = dto.BarNumber,
                Specializations = dto.Specializations,
                IsActivated = false
            };

            _context.ServiceProviders.Add(request);
            await _context.SaveChangesAsync();
            await _notification.PushAsync(request.UserId,
               "Service Provider Request Submitted",
               $"Your request for Service provider {request.Id} has been submitted.");


            await _activityLogger.LogAsync(ActivityEventType.ServiceProviderRequest, request.UserId, request.Id, dto);

            return Ok(new { Signal = true, Message = "Your request has been submitted successfully", Data = (object)null });
        }

        [HttpGet("GetUserPlanRequests/{userId:guid}")]
        public async Task<IActionResult> GetUserRequests(Guid userId)
        {
            var requests = await _context.RequestPlans
                .Where(r => r.UserId == userId)
                .Include(r => r.Plan)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "User requests fetched",
                Data = requests
            });
        }

       

    }
}
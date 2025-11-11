using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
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
        public UsersController(DbEntity context)
        {
            _context = context;
        }

        // GET ALL USERS
        [HttpGet("get-all-users")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                    .ThenInclude(r => r.Permissions)
                .Include(u => u.ServiceProvider)
                .Include(u => u.Conversations)
                    .ThenInclude(c => c.Messages)
                .Select(u => new UserDto
                {
                    Name = u.Name,
                    Image = u.Image,
                    Email = u.Email,
                    Phone = u.Phone,
                    Address = u.Address,
                    IsEmailConfirmed = u.IsEmailConfirmed,
                    ServiceProvider = u.ServiceProvider != null ? new ServiceProviderDto
                    {
                        Id = u.ServiceProvider.Id,
                        Services = u.ServiceProvider.Services,
                        Specializations = u.ServiceProvider.Specializations,
                        License = u.ServiceProvider.License,
                        BarNumber = u.ServiceProvider.BarNumber,
                        ExperienceYears = u.ServiceProvider.ExperienceYears,
                        IsActivated = u.ServiceProvider.IsActivated
                    } : null,
                    Role = new RoleWithPermissionsDto
                    {
                        Id = u.Role.Id,
                        Name = u.Role.Name,
                        Description = u.Role.Description,
                        Permissions = u.Role.Permissions
                            .Select(p => new PermissionDto
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Endpoint = p.Endpoint,
                                Method = p.Method,
                                Description = p.Description
                            }).ToList()
                    },
                })
                .ToListAsync();

            return Ok(new { success = true, data = users });
        }

        // GET USER BY ID
        [HttpGet("get-user-by-id/{id}")]
        public async Task<ActionResult> GetUserById(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                    .ThenInclude(r => r.Permissions)
                .Include(u => u.ServiceProvider)
                .Include(u => u.Conversations)
                    .ThenInclude(c => c.Messages)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { success = false, message = "User not found" });

            var dto = new UserDto
            {
                Name = user.Name,
                Image = user.Image,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                IsEmailConfirmed = user.IsEmailConfirmed,
                Role = new RoleWithPermissionsDto
                {
                    Id = user.Role.Id,
                    Name = user.Role.Name,
                    Description = user.Role.Description,
                    CreatedAt = user.Role.CreatedAt,
                    Permissions = user.Role.Permissions
                        .Select(p => new PermissionDto
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Endpoint = p.Endpoint,
                            Method = p.Method,
                            Description = p.Description
                        }).ToList()
                },
                ServiceProvider = user.ServiceProvider == null ? null : new ServiceProviderDto
                {
                    BarNumber = user.ServiceProvider.BarNumber,
                    ExperienceYears = user.ServiceProvider.ExperienceYears,
                    License = user.ServiceProvider.License,
                    Services = user.ServiceProvider.Services,
                    Specializations = user.ServiceProvider.Specializations,
                    IsActivated = user.ServiceProvider.IsActivated,
                },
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
            return Ok(new { success = true, data = dto });
        }

        // GET USERS THAT HAVE SERVICE PROVIDERS
        [HttpGet("service-providers/users")]
        public async Task<ActionResult> GetUsersWithServiceProvider()
        {
            var users = await _context.Users
                .Where(u => u.ServiceProvider != null)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    RoleName = u.Role.Name,
                    ServiceProvider = new
                    {
                        u.ServiceProvider.Id,
                        u.ServiceProvider.Services,
                        u.ServiceProvider.Specializations,
                        u.ServiceProvider.License,
                        u.ServiceProvider.BarNumber,
                        u.ServiceProvider.ExperienceYears,
                        u.ServiceProvider.IsActivated
                    }
                })
                .ToListAsync();

            return Ok(new { success = true, data = users });
        }

        // GET USERS WITH SERVICE PROVIDERS FILTERED BY STATUS
        [HttpGet("service-providers/users/filter")]
        public async Task<ActionResult> GetServiceProvidersByStatus([FromQuery] bool isActive)
        {
            var users = await _context.Users
                .Where(u => u.ServiceProvider != null && u.ServiceProvider.IsActivated == isActive)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.Address,
                    u.Phone,
                    RoleName = u.Role.Name,
                    ServiceProvider = new
                    {
                        u.ServiceProvider.Id,
                        u.ServiceProvider.Services,
                        u.ServiceProvider.Specializations,
                        u.ServiceProvider.License,
                        u.ServiceProvider.BarNumber,
                        u.ServiceProvider.ExperienceYears,
                        u.ServiceProvider.IsActivated
                    }
                })
                .ToListAsync();

            if (!users.Any())
                return NotFound(new
                {
                    success = false,
                    message = isActive
                        ? "No active service providers found."
                        : "No inactive service providers found."
                });

            return Ok(new { success = true, data = users });
        }

        // ADD USER
        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new User
            {
                Id = Guid.NewGuid(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash),
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Image = dto.Image,
                IsEmailConfirmed = false
            };

            if (dto.Role != null)
            {
                Role role;
                if (dto.Role.Id != null)
                {
                    role = await _context.Roles
                        .Include(r => r.Permissions)
                        .FirstOrDefaultAsync(r => r.Id == dto.Role.Id);

                    if (role == null)
                        return BadRequest(new { success = false, message = "Invalid RoleId" });
                }
                else
                {
                    role = new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = dto.Role.Name,
                        Description = dto.Role.Description,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Roles.Add(role);
                }

                user.Role = role;

                if (dto.PermissionIds != null && dto.PermissionIds.Any())
                {
                    var permissions = await _context.Permissions
                        .Where(p => dto.PermissionIds.Contains(p.Id))
                        .ToListAsync();

                    role.Permissions = permissions;
                }
            }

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

            return Ok(new { success = true, message = "User created successfully." });
        }

        // UPDATE USER
        [HttpPut("update-user/{id:guid}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .Include(u => u.ServiceProvider)
                .Include(u => u.Role)
                    .ThenInclude(r => r.Permissions)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { success = false, message = "User not found." });

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.Address = dto.Address;
            user.Image = dto.Image;

            if (dto.Role != null)
            {
                Role role;
                if (dto.Role.Id != null)
                {
                    role = await _context.Roles
                        .Include(r => r.Permissions)
                        .FirstOrDefaultAsync(r => r.Id == dto.Role.Id);

                    if (role == null)
                        return BadRequest(new { success = false, message = "Invalid RoleId" });

                    role.Name = dto.Role.Name;
                    role.Description = dto.Role.Description;
                }
                else
                {
                    role = new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = dto.Role.Name,
                        Description = dto.Role.Description,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Roles.Add(role);
                }

                user.Role = role;

                if (dto.PermissionIds != null && dto.PermissionIds.Any())
                {
                    var permissions = await _context.Permissions
                        .Where(p => dto.PermissionIds.Contains(p.Id))
                        .ToListAsync();

                    var existingPermissionIds = user.Role.Permissions.Select(p => p.Id).ToList();
                    var newPermissions = permissions
                        .Where(p => !existingPermissionIds.Contains(p.Id))
                        .ToList();

                    foreach (var perm in newPermissions)
                    {
                        user.Role.Permissions.Add(perm);
                    }
                }
            }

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
                    user.ServiceProvider.BarNumber = dto.ServiceProvider.BarNumber;
                    user.ServiceProvider.License = dto.ServiceProvider.License;
                    user.ServiceProvider.ExperienceYears = dto.ServiceProvider.ExperienceYears;
                    user.ServiceProvider.Services = dto.ServiceProvider.Services;
                    user.ServiceProvider.Specializations = dto.ServiceProvider.Specializations;
                    user.ServiceProvider.IsActivated = dto.ServiceProvider.IsActivated;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "User updated successfully." });
        }

        // DELETE USER
        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.ServiceProvider)
                .Include(u => u.Role)
                    .ThenInclude(r => r.Permissions)
                .Include(u => u.Conversations)
                    .ThenInclude(c => c.Messages)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { success = false, message = "User not found." });

            if (user.ServiceProvider != null)
                _context.ServiceProviders.Remove(user.ServiceProvider);

            if (user.Role != null)
            {
                var roleId = user.Role.Id;
                bool roleUsedByOthers = await _context.Users.AnyAsync(u => u.Id != id && u.Role.Id == roleId);

                if (!roleUsedByOthers)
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

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "User, conversations and messages deleted successfully." });
        }

        [Authorize]
        [HttpPost("request-service-provider")]
        public async Task<IActionResult> CreateRequest([FromBody] InputServiceProviderDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized(new { success = false, message = "User not authenticated" });

            var userId = Guid.Parse(userIdClaim);

            bool alreadyExists = await _context.ServiceProviders
                .AnyAsync(sp => sp.UserId == userId);

            if (alreadyExists)
                return BadRequest(new { success = false, message = "You already have a pending request." });

            var request = new ServiceProvider
            {
                UserId = userId,
                License = dto.License,
                ExperienceYears = dto.ExperienceYears,
                Services = dto.Services,
                BarNumber = dto.BarNumber,
                Specializations = dto.Specializations
            };

            _context.ServiceProviders.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Your request has been submitted successfully." });
        }


        // GET USER PLAN BY ID
        [HttpGet("get-user-plan-by-id/{id:guid}")]
        public async Task<IActionResult> GetEffectivePlan(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound("User not found.");

            Guid? effectivePlanId = null;
            string message = "";

            if (user.Company != null)
            {
                if (user.IsOwner)
                {
                    effectivePlanId = (Guid?)user.Company.PlanId;
                    message = "Company Owner";
                }
                else
                {
                    effectivePlanId = null;
                    message = "Company User";
                }
            }
            else
            {
                effectivePlanId = user.PlanId;
                message = "User";
            }

            return Ok(new
            {
                UserId = user.Id,
                EffectivePlanId = effectivePlanId,
                message
            });
        }


        //ADD USER PLAN BY ID
        [HttpPost("add-user-plan-by-id/{id:guid}")]
        public async Task<IActionResult> AssignPlan(Guid id, [FromBody] Guid? planId)
        {
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound("User not found.");
            string message = "";

            if (user.Company != null)
            {
                if (user.IsOwner)
                {
                    user.PlanId = user.Company.PlanId;
                    message = "Company Owner";
                }
                else
                {
                    user.PlanId = null;
                    message = "Company User";
                }
            }
            else
            {
                user.PlanId = planId;
                message = "User";
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                UserId = user.Id,
                AssignedPlanId = user.PlanId,
                message
            });
        }


        // create user company
        [HttpPost("create-user-company{userId}")]
        public async Task<IActionResult> CreateCompanyForUser(Guid userId, [FromBody] CompanyDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            if (user.CompanyId != null)
                return BadRequest("User already has a company.");

            var company = new Company
            {
                Name = dto.Name,
                Address = dto.Address,
                Logo = dto.Logo
            };
            user.Company = company;
            user.IsOwner = true;

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                UserId = user.Id,
                CompanyId = company.Id,
                CompanyName = company.Name,
                CompanyAddress = company.Address,
                
                Message = "Company created and user set as owner"
            });
        }

    }
}

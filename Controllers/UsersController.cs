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

        #region GET USERS

        [HttpGet("get-all-users")]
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
                    Phone = u.Phone,
                    Address = u.Address,

                    Role = u.Role == null ? null : new RoleWithPermissionsDto
                    {
                        Id = u.Role.Id,
                        Name = u.Role.Name,
                        Permissions = u.Role.Permissions == null
                            ? new List<PermissionDto>()
                            : u.Role.Permissions.Select(p => new PermissionDto
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Description = p.Description
                            }).ToList()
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



        [HttpGet("get-user-by-id/{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role).ThenInclude(r => r.Permissions)
                .Include(u => u.ServiceProvider)
                .Include(u => u.Conversations).ThenInclude(c => c.Messages)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            var dto = new UserDto
            {
                Id =user.Id,
                IdentificationNumber = user.IdentificationNumber,
                Name = user.Name,
                Image = user.Image,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                IsEmailConfirmed = user.IsEmailConfirmed,
                Role = user.Role != null ? new RoleWithPermissionsDto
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
                ServiceProvider = user.ServiceProvider != null ? new ServiceProviderDto
                {
                    Id = user.ServiceProvider.Id,
                    BarNumber = user.ServiceProvider.BarNumber,
                    License = user.ServiceProvider.License,
                    ExperienceYears = user.ServiceProvider.ExperienceYears,
                    Services = user.ServiceProvider.Services,
                    Specializations = user.ServiceProvider.Specializations,
                    IsActivated = user.ServiceProvider.IsActivated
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

        #endregion

        #region ADD/UPDATE USER

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Signal = false, Message = "Invalid input data", Data = (object)null });

            var user = new User
            {
                Id = Guid.NewGuid(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash),
                Name = dto.Name,
                JobTitle = dto.JobTitle,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Image = dto.Image,
                IsEmailConfirmed = false
            };

            // Role assignment
            if (dto.Role != null)
            {
                Role role = null;
                if (dto.Role.Id != null)
                {
                    role = await _context.Roles.Include(r => r.Permissions)
                        .FirstOrDefaultAsync(r => r.Id == dto.Role.Id);
                    if (role == null)
                        return BadRequest(new { Signal = false, Message = "Invalid RoleId", Data = (object)null });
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

            // ServiceProvider assignment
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

            return Ok(new { Signal = true, Message = "User created successfully", Data = new { user.Id, user.Name, user.Email } });
        }

        [HttpPut("update-user/{id:guid}")]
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

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.Address = dto.Address;
            user.Image = dto.Image;

            // Update Role
            if (dto.Role != null)
            {
                Role role = null;
                if (dto.Role.Id != null)
                {
                    role = await _context.Roles.Include(r => r.Permissions)
                        .FirstOrDefaultAsync(r => r.Id == dto.Role.Id);
                    if (role == null)
                        return BadRequest(new { Signal = false, Message = "Invalid RoleId", Data = (object)null });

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
                    var newPermissions = permissions.Where(p => !existingPermissionIds.Contains(p.Id)).ToList();

                    foreach (var perm in newPermissions)
                        user.Role.Permissions.Add(perm);
                }
            }

            // Update ServiceProvider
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

            return Ok(new { Signal = true, Message = "User updated successfully", Data = new { user.Id, user.Name } });
        }

        #endregion

        #region DELETE USER

        [HttpDelete("delete-user/{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.ServiceProvider)
                .Include(u => u.Role).ThenInclude(r => r.Permissions)
                .Include(u => u.Conversations).ThenInclude(c => c.Messages)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            // Remove ServiceProvider
            if (user.ServiceProvider != null)
                _context.ServiceProviders.Remove(user.ServiceProvider);

            // Remove Role if not used by others
            if (user.Role != null)
            {
                bool roleUsedByOthers = await _context.Users.AnyAsync(u => u.Id != id && u.Role.Id == user.Role.Id);
                if (!roleUsedByOthers)
                    _context.Roles.Remove(user.Role);
            }

            // Remove conversations & messages
            if (user.Conversations != null && user.Conversations.Any())
            {
                foreach (var conv in user.Conversations)
                    if (conv.Messages != null) _context.Messages.RemoveRange(conv.Messages);

                _context.Conversations.RemoveRange(user.Conversations);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { Signal = true, Message = "User, conversations, and messages deleted successfully", Data = (object)null });
        }

        #endregion

        #region SERVICE PROVIDER REQUEST

        [HttpPost("request-service-provider")]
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

            return Ok(new { Signal = true, Message = "Your request has been submitted successfully", Data = (object)null });
        }

        #endregion

        #region USER PLAN MANAGEMENT

        [HttpGet("get-user-plan/{id:guid}")]
        public async Task<IActionResult> GetUserPlan(Guid id)
        {
            var user = await _context.Users.Include(u => u.Company).FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            Guid? effectivePlanId = null;
            string message = "";

            if (user.Company != null)
            {
                effectivePlanId = user.IsOwner ? user.Company.PlanId : null;
                message = user.IsOwner ? "Company Owner" : "Company User";
            }
            else
            {
                effectivePlanId = user.PlanId;
                message = "Individual User";
            }

            return Ok(new { Signal = true, Message = message, Data = new { UserId = user.Id, EffectivePlanId = effectivePlanId } });
        }

        [HttpPost("assign-user-plan/{id:guid}")]
        public async Task<IActionResult> AssignUserPlan(Guid id, [FromBody] Guid planId)
        {
            var user = await _context.Users.Include(u => u.Company).FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            string message = "";
            if (user.Company != null)
            {
                user.PlanId = user.IsOwner ? user.Company.PlanId : Guid.Empty;

                message = user.IsOwner ? "Company Owner" : "Company User";
            }
            else
            {
                user.PlanId = planId;
                message = "Individual User";
            }

            await _context.SaveChangesAsync();
            return Ok(new { Signal = true, Message = message, Data = new { UserId = user.Id, AssignedPlanId = user.PlanId } });
        }

        #endregion

        #region COMPANY MANAGEMENT

        [HttpPost("create-user-company/{userId:guid}")]
        public async Task<IActionResult> CreateCompanyForUser(Guid userId, [FromBody] CompanyDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            if (user.CompanyId != null)
                return BadRequest(new { Signal = false, Message = "User already has a company", Data = (object)null });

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

            return Ok(new { Signal = true, Message = "Company created and user set as owner", Data = new { UserId = user.Id, CompanyId = company.Id, CompanyName = company.Name } });
        }

        #endregion
    }
}

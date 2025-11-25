using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using Fermy_BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompanieController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IStringLocalizer<CompanieController> _localizer;
        private readonly ActivityLogger _activityLogger;
        private readonly NotificationService _notification;

        public CompanieController(DbEntity context, IStringLocalizer<CompanieController> localizer, ActivityLogger activityLogger, NotificationService notification)
        {
            _context = context;
            _localizer = localizer;
            _activityLogger = activityLogger;
            _notification  = notification;
        }

        [HttpPost("CreateCompany")]
        public async Task<IActionResult> CreateCompany(CompanyDto dto)
        {
            var defaultPlan = await _context.Plans.FirstOrDefaultAsync(p => p.IsDefault == true && p.Type == "Company");
            if (defaultPlan == null)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Default user plan not found."]
                }); 
            var company = new Company
                {

                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Address = dto.Address,
                    Logo = dto.Logo,
                    CreatedAt = DateTime.UtcNow,
                    PlanId = defaultPlan.Id,
                    PlanStartDate = DateTime.UtcNow,
                    PlanEndDate = DateTime.UtcNow.AddDays(defaultPlan.DurationInDays),
            };
               
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            await _activityLogger.LogAsync(
                ActivityEventType.AddCompany,
                company.Id,
                detailsObj: new { name = company.Name, address = company.Address }     
                );
            return Ok(new
            {
                signal = true,
                data = dto,
                message = _localizer["CompanyCreated"]
            });
        }

        [HttpPost("CreateCompanyForUser/{userId:guid}")]
        public async Task<IActionResult> CreateCompanyForUser(Guid userId, [FromBody] CompanyDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            if (user.CompanyId != null)
                return BadRequest(new { Signal = false, Message = "User already has a company", Data = (object)null });

            var defaultPlan = await _context.Plans.FirstOrDefaultAsync(p => p.IsDefault == true && p.Type == "Company");
            if (defaultPlan == null)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Default user plan not found."]
                });

            var company = new Company
            {
                Name = dto.Name,
                Address = dto.Address,
                Logo = dto.Logo,
                CreatedAt = DateTime.UtcNow,
                PlanId = defaultPlan.Id,
                PlanStartDate = DateTime.UtcNow,
                PlanEndDate = DateTime.UtcNow.AddDays(defaultPlan.DurationInDays),
            };

            user.Company = company;
            user.IsOwner = true;

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            await _activityLogger.LogAsync(
            ActivityEventType.Register,
            userId: user.Id,
            detailsObj: new { user.Email, user.Name ,company.Id }
            );

            return Ok(new { Signal = true, Message = "Company created and user set as owner", Data = new { UserId = user.Id, CompanyId = company.Id, CompanyName = company.Name } });
        }

        [HttpGet("GetAllCompanies")]
        public async Task<IActionResult> GetAll()
        {
            var companies = await _context.Companies
                .Include(c => c.Plan)
                .ToListAsync();

            return Ok(new
            {
                signal = true,
                data = companies,
                message = _localizer["CompaniesRetrieved"]
            });
        }

        [HttpGet("GetCompanyById/{id:guid}")]
        public async Task<IActionResult> GetCompanyById(Guid id)
        {
            var company = await _context.Companies
                .Include(c => c.Plan)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                return NotFound(new
                {
                    signal = false,
                    data = (object?)null,
                    message = _localizer["CompanyNotFound"]
                });
            }

            return Ok(new
            {
                signal = true,
                data = company,
                message = _localizer["CompanyRetrieved"]
            });
        }

        [HttpGet("GetCompanySubUsers/{userId}")]
        public async Task<IActionResult> GetCompanySubUsers(Guid userId)
        {
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            if (user.CompanyId == null)
                return Ok(new { Signal = true, Message = "User has no company", Data = new List<UserDto>() });

            var companyUsers = await _context.Users
                .Where(x => x.CompanyId == user.CompanyId)
                .Include(u => u.Role)
                    .ThenInclude(r => r.Permissions)
                .Include(u => u.Company)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    IdentificationNumber = u.IdentificationNumber,
                    Name = u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    Address = u.Address,

                    Role = u.Role == null ? null : new RoleDto
                    {
                        Id = u.Role.Id,
                        Name = u.Role.Name,
                        Permissions = u.Role.Permissions.Select(p => new PermissionDto
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Description = p.Description
                        }).ToList()
                    },

                    Company = u.Company == null ? null : new UserCompanyDto
                    {
                        Id = u.Company.Id,
                        Name = u.Company.Name,
                        Logo = u.Company.Logo
                    }
                })
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Company users fetched successfully",
                Data = companyUsers
            });
        }

        [HttpGet("GetCompanyPlanRequests/{companyId:guid}")]
        public async Task<IActionResult> GetCompanyRequests(Guid companyId)
        {
            var requests = await _context.RequestPlans
                .Where(r => r.companyId == companyId)
                .Include(r => r.User)
                .Include(r => r.Plan)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Company requests fetched",
                Data = requests
            });
        }

        [HttpPut("UpdateCompany/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, CompanyDto dto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound(new
                {
                    signal = false,
                    data = (object?)null,
                    message = _localizer["CompanyNotFound"]
                });
            }

            if (dto.Name != null)
                company.Name = dto.Name;

            if (dto.Logo != null)
                company.Logo = dto.Logo;

            if (dto.Address != null)
                company.Address = dto.Address;

            if (dto.PlanId != null)
                company.PlanId = dto.PlanId;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = company,
                message = _localizer["CompanyUpdated"]
            });
        }

        [HttpDelete("DeleteCompany/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound(new
                {
                    signal = false,
                    data = (object?)null,
                    message = _localizer["CompanyNotFound"]
                });
            }

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = (object?)null,
                message = _localizer["CompanyDeleted"]
            });
        }
    }
}

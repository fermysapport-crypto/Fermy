using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Helpers;
using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminDashboardController : Controller
    {
        private readonly DbEntity _context;

        public AdminDashboardController(DbEntity context, GenerateIdentificationNumber generateIdentificationNumber)
        {
            _context = context;
        }

        [HttpGet("get-plan-type-by-user-id/{id:guid}")]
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


        [HttpGet("get-plans-with-features-by-type/{type}")]
        public async Task<IActionResult> GetPlansByType(string type)
        {
            var plans = await _context.Plans
                .Where(p => p.Type.ToLower() == type.ToLower())
                .Include(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature)
                .ToListAsync();

            if (plans == null || !plans.Any())
                return NotFound(new
                {
                    Signal = false,
                    Message = "No plans found for the specified type",
                    Data = (object)null
                });

            var result = plans.Select(p => new UserPlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationInDays = p.DurationInDays,
                IsDefault = p.IsDefault,
                Features = p.PlanFeatures.Select(pf => new UserPlanFeatureDto
                {
                    FeatureId = pf.Feature.Id,
                    FeatureName = pf.Feature.Name,
                    FeatureDescription = pf.Feature.Description,
                    UsageWindowInDays = pf.UsageWindowInDays,
                    UsageLimit = pf.UsageLimit
                }).ToList()
            }).ToList();

            return Ok(new
            {
                Signal = true,
                Message = "Plans fetched successfully",
                Data = result
            });
        }


        [HttpPost("assign-user-or-company-plan/{userid:guid}")]
        public async Task<IActionResult> AssignUserPlan(Guid userid, [FromBody] Guid planId)
        {
            var user = await _context.Users
                .Include(u => u.Company)
                    .ThenInclude(c => c.Plan)
                .FirstOrDefaultAsync(u => u.Id == userid);

            var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == planId);
            if (plan == null)
                return NotFound(new { Signal = false, Message = "Plan not found", Data = (object)null });

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            string message = "";

            if (user.Company != null)
            {
                if (user.IsOwner)
                {
                        user.Company.PlanId = planId;

                        user.Company.PlanStartDate = DateTime.UtcNow;

                        user.Company.PlanEndDate = DateTime.UtcNow.AddDays(plan.DurationInDays);
                    
                    return Ok(new
                    {
                        Signal = true,
                        Message = "Company plan assigned suc",
                        Data = new
                        {
                            CompanyId = user.Company.Id,
                            AssignedPlanId = user.PlanId,
                            StartDate = user.PlanStartDate,
                            EndDate = user.PlanEndDate
                        }
                    });
                }
                else
                {
                    user.Company.PlanId = Guid.Empty;
                    user.Company.PlanStartDate = null;
                    user.Company.PlanEndDate = null;

                    return Ok(new
                    {
                        Signal = true,
                        Message = "user is a Company Member",
                        Data = new
                        {
                            CompanyId = user.Company.Id,
                            AssignedPlanId = user.PlanId,
                            StartDate = user.PlanStartDate,
                            EndDate = user.PlanEndDate
                        }
                    });
                }
            }
            else
            {
              
                user.PlanId = planId;

                user.PlanStartDate = DateTime.UtcNow;

                user.PlanEndDate = DateTime.UtcNow.AddDays(plan.DurationInDays);

                message = "Individual User assigned plan successfully";
            }
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = message,
                Data = new
                {
                    UserId = user.Id,
                    AssignedPlanId = user.PlanId,
                    StartDate = user.PlanStartDate,
                    EndDate = user.PlanEndDate
                }
            });
        }

        [HttpGet("get-service-providers-users-with-optional-filter-isactive")]
        public async Task<IActionResult> GetServiceProviders([FromQuery] bool? isActive)
        {
            var query = _context.Users
                .Include(u => u.ServiceProvider)
                .Where(u => u.ServiceProvider != null)
                .AsQueryable();

            // Filter by activation status
            if (isActive.HasValue)
                query = query.Where(u => u.ServiceProvider.IsActivated == isActive.Value);

            var results = await query.Select(u => new UserWithServiceProviderDto
            {
                UserId = u.Id,
                Name = u.Name,
                Email = u.Email,

                License = u.ServiceProvider.License,
                BarNumber = u.ServiceProvider.BarNumber,
                Services = u.ServiceProvider.Services,
                Specializations = u.ServiceProvider.Specializations,
                ExperienceYears = u.ServiceProvider.ExperienceYears,
                IsActivated = u.ServiceProvider.IsActivated
            })
            .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Service providers fetched successfully",
                Data = results
            });
        }


    }
}

using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using Fermy_BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlansController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly ActivityLogger _activityLogger;
        private readonly NotificationService _notification;
        public PlansController(DbEntity context, ActivityLogger activityLogger, NotificationService notification)
        {
            _context = context;
            _activityLogger = activityLogger;
            _notification = notification;
        }

        [HttpPost("CreatePlan")]
        public async Task<ActionResult<Plan>> CreatePlan([FromBody] Plan plan)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validate PlanFeatures
            if (plan.PlanFeatures != null && plan.PlanFeatures.GroupBy(pf => pf.FeatureId).Any(g => g.Count() > 1))
                return BadRequest("Duplicate FeatureId in PlanFeatures");

            _context.Plans.Add(plan);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPlan), new { id = plan.Id }, plan);
        }

        [HttpPut("UpdatePlan/{id}")]
        public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] Plan dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    Signal = false,
                    Message = "Invalid data",
                    Data = ModelState
                });

            var plan = await _context.Plans
                .Include(p => p.PlanFeatures)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = "Plan not found",
                    Data = (object)null
                });

            if (dto.Name != null)
                plan.Name = dto.Name;

            if (dto.Description != null)
                plan.Description = dto.Description;

            if (dto.Price != null)
                plan.Price = dto.Price;

            if (dto.DurationInDays != null)
                plan.DurationInDays = dto.DurationInDays;

            if (dto.IsDefault != null)
                plan.IsDefault = dto.IsDefault;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Plan updated successfully",
                Data = plan
            });
        }
        [HttpGet("GetPlans")]
        public async Task<ActionResult<IEnumerable<Plan>>> GetPlans() =>
            await _context.Plans
                .Include(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature)
                .ToListAsync();

        [HttpGet("GetPlan/{id}")]
        public async Task<ActionResult<Plan>> GetPlan(Guid id)
        {
            var plan = await _context.Plans
                .Include(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature)
                .FirstOrDefaultAsync(p => p.Id == id);

            return plan is not null ? Ok(plan) : NotFound();
        }

        [HttpGet("GetUserAvailablePlans/{id:guid}")]
        public async Task<IActionResult> GetUserAvailablePlans(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound(new { Signal = false, Message = "User not found", Data = (object)null });

            string planType = "";
            string message = "";
            Guid? effectivePlanId = null;

            if (user.Company != null)
            {
                if (user.IsOwner)
                {
                    planType = "Company";
                    message = "Company Owner";
                    effectivePlanId = user.Company.PlanId;
                }
                else
                {
                    planType = "Company";
                    message = "Company User";
                    effectivePlanId = user.Company.PlanId;
                }
            }
            else
            {
                planType = "User";
                message = "Individual User";
                effectivePlanId = user.PlanId;
            }

            var plans = await _context.Plans
                .Where(p => p.Type.ToLower() == planType.ToLower())
                .Include(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature)
                .ToListAsync();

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
                Message = message,
                Data = new
                {
                    UserId = user.Id,
                    UserType = message,
                    CurrentPlanId = effectivePlanId,
                    AvailablePlans = result
                }
            });
        }

        [HttpPost("RequestPlan")]
        public async Task<IActionResult> RequestPlan([FromBody] CreateRequestPlanDto dto)
        {
            var planRequest = new RequestPlan
            {
                UserId = dto.UserId,
                companyId = dto.CompanyId,
                PlanId = dto.PlanId,
                RequestType = dto.RequestType,
                Notes = dto.Notes
            };

            _context.RequestPlans.Add(planRequest);
            await _context.SaveChangesAsync();
            await _notification.PushAsync(dto.UserId,
                "Plan Request Submitted",
                $"Your request for plan {dto.PlanId} has been submitted.");


            await _activityLogger.LogAsync(ActivityEventType.SubscriptionRequested, dto.UserId, planRequest.Id, dto);

            return Ok(new
            {
                Signal = true,
                Message = "Plan request submitted successfully",
                Data = planRequest
            });
        }

        [HttpDelete("DeletePlan/{id}")]
        public async Task<IActionResult> DeletePlan(Guid id)
        {
            var plan = await _context.Plans.FindAsync(id);
            if (plan == null) return NotFound();

            _context.Plans.Remove(plan);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
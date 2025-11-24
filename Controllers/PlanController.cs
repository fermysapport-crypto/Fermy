using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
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
        public PlansController(DbEntity context) => _context = context;

        [HttpGet("get-all-plans")]
        public async Task<ActionResult<IEnumerable<Plan>>> GetPlans() =>
            await _context.Plans
                .Include(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature)
                .ToListAsync();

        [HttpGet("get-plan-by-id/{id}")]
        public async Task<ActionResult<Plan>> GetPlan(Guid id)
        {
            var plan = await _context.Plans
                .Include(p => p.PlanFeatures)
                    .ThenInclude(pf => pf.Feature)
                .FirstOrDefaultAsync(p => p.Id == id);

            return plan is not null ? Ok(plan) : NotFound();
        }

        [HttpPost("add-plan")]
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

        [HttpPut("edite-plan-by-id/{id}")]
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

        [HttpDelete("delete-plan-by-id/{id}")]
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
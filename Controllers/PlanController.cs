using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[Route("api/[controller]")]
[ApiController]
public class PlansController : ControllerBase
{
    private readonly DbEntity _context;
    public PlansController(DbEntity context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Plan>>> GetPlans() =>
        await _context.Plans
            .Include(p => p.PlanFeatures)
                .ThenInclude(pf => pf.Feature)
            .ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Plan>> GetPlan(Guid id)
    {
        var plan = await _context.Plans
            .Include(p => p.PlanFeatures)
                .ThenInclude(pf => pf.Feature)
            .FirstOrDefaultAsync(p => p.Id == id);

        return plan is not null ? Ok(plan) : NotFound();
    }

    [HttpPost]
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

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] Plan updatedPlan)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var plan = await _context.Plans.Include(p => p.PlanFeatures).FirstOrDefaultAsync(p => p.Id == id);
        if (plan == null) return NotFound();

        plan.Name = updatedPlan.Name;
        plan.Description = updatedPlan.Description;
        plan.Price = updatedPlan.Price;
        plan.DurationInDays = updatedPlan.DurationInDays;
        plan.IsDefault = updatedPlan.IsDefault;

        // Update PlanFeatures
        plan.PlanFeatures.Clear();
        if (updatedPlan.PlanFeatures != null)
        {
            foreach (var pf in updatedPlan.PlanFeatures)
            {
                if (pf.MaxUsagePerMonth < 1)
                    return BadRequest("MaxUsagePerMonth must be >= 1");

                plan.PlanFeatures.Add(new PlanFeature
                {
                    FeatureId = pf.FeatureId,
                    MaxUsagePerMonth = pf.MaxUsagePerMonth
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok(plan);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlan(Guid id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return NotFound();

        _context.Plans.Remove(plan);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

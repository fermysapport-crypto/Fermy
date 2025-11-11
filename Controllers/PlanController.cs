using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.Models.Data;

[Route("api/[controller]")]
[ApiController]
public class PlanController : ControllerBase
{
    private readonly DbEntity _context;

    public PlanController(DbEntity context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var plans = await _context.Plans.ToListAsync();
        return Ok(plans);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var plan = await _context.Plans
            .Include(p => p.Companies)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan == null)
            return NotFound();

        return Ok(plan);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Plan dto)
    {
        _context.Plans.Add(dto);
        await _context.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Plan dto)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return NotFound();

        plan.Name = dto.Name;
        plan.Description = dto.Description;
        plan.Price = dto.Price;
        plan.DurationInDays = dto.DurationInDays;
        plan.IsDefault = dto.IsDefault;

        await _context.SaveChangesAsync();
        return Ok(plan);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return NotFound();

        _context.Plans.Remove(plan);
        await _context.SaveChangesAsync();
        return Ok();
    }
}

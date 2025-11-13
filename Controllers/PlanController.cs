using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.Models.Data;
using Microsoft.Extensions.Localization;

[Route("api/[controller]")]
[ApiController]
public class PlanController : ControllerBase
{
    private readonly DbEntity _context;
    private readonly IStringLocalizer<PlanController> _localizer;

    public PlanController(DbEntity context, IStringLocalizer<PlanController> localizer)
    {
        _context = context;
        _localizer = localizer;
    }

    // Get all plans
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var plans = await _context.Plans.ToListAsync();
        return Ok(new
        {
            Signal = true,
            Message = _localizer["PlansFetched"],
            Data = plans
        });
    }

    // Get plan by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var plan = await _context.Plans
            .Include(p => p.Companies)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan == null)
            return NotFound(new { Signal = false, Message = _localizer["PlanNotFound"], Data = (object)null });

        return Ok(new
        {
            Signal = true,
            Message = _localizer["PlanFetched"],
            Data = plan
        });
    }

    // Create new plan
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Plan dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { Signal = false, Message = _localizer["InvalidData"], Data = (object)null });

        _context.Plans.Add(dto);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Signal = true,
            Message = _localizer["PlanCreated"],
            Data = dto
        });
    }

    // Update plan
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Plan dto)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null)
            return NotFound(new { Signal = false, Message = _localizer["PlanNotFound"], Data = (object)null });

        plan.Name = dto.Name;
        plan.Description = dto.Description;
        plan.Price = dto.Price;
        plan.DurationInDays = dto.DurationInDays;
        plan.IsDefault = dto.IsDefault;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Signal = true,
            Message = _localizer["PlanUpdated"],
            Data = plan
        });
    }

    // Delete plan
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null)
            return NotFound(new { Signal = false, Message = _localizer["PlanNotFound"], Data = (object)null });

        _context.Plans.Remove(plan);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Signal = true,
            Message = _localizer["PlanDeleted"],
            Data = (object)null
        });
    }
}

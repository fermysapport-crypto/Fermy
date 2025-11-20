using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[Route("api/[controller]")]
[ApiController]
public class FeaturesController : ControllerBase
{
    private readonly DbEntity _context;
    public FeaturesController(DbEntity context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Feature>>> GetFeatures() =>
        await _context.Features.Include(f => f.Permission).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Feature>> GetFeature(int id)
    {
        var feature = await _context.Features.Include(f => f.Permission).FirstOrDefaultAsync(f => f.Id == id);
        return feature is not null ? Ok(feature) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Feature>> CreateFeature([FromBody] Feature feature)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        _context.Features.Add(feature);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetFeature), new { id = feature.Id }, feature);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFeature(int id, [FromBody] Feature updated)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var feature = await _context.Features.FindAsync(id);
        if (feature == null) return NotFound();

        feature.Name = updated.Name;
        feature.Description = updated.Description;
        feature.PermissionId = updated.PermissionId;

        await _context.SaveChangesAsync();
        return Ok(feature);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFeature(int id)
    {
        var feature = await _context.Features.FindAsync(id);
        if (feature == null) return NotFound();

        _context.Features.Remove(feature);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

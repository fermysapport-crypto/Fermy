using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

[Route("api/[controller]")]
[ApiController]
public class FeaturesController : ControllerBase
{
    private readonly DbEntity _context;
    public FeaturesController(DbEntity context) => _context = context;


    // ============================
    // GET ALL
    // ============================
    [HttpGet]
    public async Task<IActionResult> GetFeatures()
    {
        var features = await _context.Features
            .Include(f => f.PermissionId)
            .ToListAsync();

        return Ok(new
        {
            Signal = true,
            Message = "Features retrieved successfully",
            Data = features
        });
    }


    // ============================
    // GET BY ID
    // ============================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetFeature(int id)
    {
        var feature = await _context.Features
            .Include(f => f.PermissionId)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (feature is null)
        {
            return NotFound(new
            {
                Signal = false,
                Message = "Feature not found",
                Data = (object)null
            });
        }

        return Ok(new
        {
            Signal = true,
            Message = "Feature retrieved successfully",
            Data = feature
        });
    }


    // ============================
    // CREATE
    // ============================
    [HttpPost]
    public async Task<IActionResult> CreateFeature([FromBody] Feature feature)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                Signal = false,
                Message = "Invalid data",
                Data = ModelState
            });
        }

        _context.Features.Add(feature);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Signal = true,
            Message = "Feature created successfully",
            Data = feature
        });
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateFeature(int id, [FromBody] Feature dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                Signal = false,
                Message = "Invalid data",
                Data = ModelState
            });
        }

        var feature = await _context.Features.FindAsync(id);

        if (feature == null)
        {
            return NotFound(new
            {
                Signal = false,
                Message = "Feature not found",
                Data = (object)null
            });
        }

        if (dto.Name != null)
            feature.Name = dto.Name;

        if (dto.Description != null)
            feature.Description = dto.Description;

        if (dto.PermissionId != null)
            feature.PermissionId = dto.PermissionId;


        await _context.SaveChangesAsync();

        return Ok(new
        {
            Signal = true,
            Message = "Feature updated successfully",
            Data = feature
        });
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteFeature(int id)
    {
        var feature = await _context.Features.FindAsync(id);

        if (feature == null)
        {
            return NotFound(new
            {
                Signal = false,
                Message = "Feature not found",
                Data = (object)null
            });
        }

        _context.Features.Remove(feature);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Signal = true,
            Message = "Feature deleted successfully",
            Data = (object)null
        });
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using  Fermy_BackEnd.Models.Data;

[Route("api/[controller]")]
[ApiController]
public class CompanieController : ControllerBase
{
    private readonly DbEntity _context;

    public CompanieController(DbEntity context)
    {
        _context = context;
    }

    [HttpGet("get-all-companies")]
    public async Task<IActionResult> GetAll()
    {
        var companies = await _context.Companies
            .Include(c => c.Plan)
            .ToListAsync();

        return Ok(companies);
    }

    [HttpGet("get-company-by-id/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var company = await _context.Companies
            .Include(c => c.Plan)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (company == null)
            return NotFound();

        return Ok(company);
    }

    [HttpPost("creat-new-company")]
    public async Task<IActionResult> Create(Company dto)
    {
        _context.Companies.Add(dto);
        await _context.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpPut("edit-company-by-id/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Company dto)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null) return NotFound();

        company.Name = dto.Name;
        company.Logo = dto.Logo;
        company.Address = dto.Address;
        company.PlanId = dto.PlanId;

        await _context.SaveChangesAsync();
        return Ok(company);
    }

    [HttpDelete("delete-company-by-id/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null) return NotFound();

        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();
        return Ok();
    }
}

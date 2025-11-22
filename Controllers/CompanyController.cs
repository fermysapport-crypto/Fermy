using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Fermy_BackEnd.Models.Data;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanieController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IStringLocalizer<CompanieController> _localizer;

        public CompanieController(DbEntity context, IStringLocalizer<CompanieController> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        [HttpGet("get-all-companies")]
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

        [HttpGet("get-company-by-id/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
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

        [HttpPost("create-new-company")]
        public async Task<IActionResult> Create(Company dto)
        {
            _context.Companies.Add(dto);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = dto,
                message = _localizer["CompanyCreated"]
            });
        }

        [HttpPut("edit-company-by-id/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, Company dto)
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

        [HttpDelete("delete-company-by-id/{id:guid}")]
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

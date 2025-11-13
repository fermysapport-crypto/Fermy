using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using Microsoft.Extensions.Localization;
using System;
using System.Threading.Tasks;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LawController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IStringLocalizer<LawController> _localizer;

        public LawController(DbEntity context, IStringLocalizer<LawController> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        //  Get all laws
        [HttpGet("all-laws")]
        public async Task<IActionResult> GetAllLaws()
        {
            var laws = await _context.Laws.Include(l => l.Articles).ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["LawsFetched"],
                Data = laws
            });
        }

        // Get law by ID
        [HttpGet("law-by-id/{id:guid}")]
        public async Task<IActionResult> GetLawById(Guid id)
        {
            var law = await _context.Laws
                .Include(l => l.Articles)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (law == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = _localizer["LawNotFound"],
                    Data = (object)null
                });

            return Ok(new
            {
                Signal = true,
                Message = _localizer["LawFetched"],
                Data = law
            });
        }

        // Add new law
        [HttpPost("add-law")]
        public async Task<IActionResult> AddLaw([FromBody] LawDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    Signal = false,
                    Message = _localizer["InvalidData"],
                    Data = (object)null
                });

            var law = new Law
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Version = dto.Version,
                IsActive = dto.IsActive,
                PublishedDate = dto.PublishedDate
            };

            _context.Laws.Add(law);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["LawAdded"],
                Data = new { law.Id }
            });
        }

        // Update law
        [HttpPut("update-law/{id:guid}")]
        public async Task<IActionResult> UpdateLaw(Guid id, [FromBody] LawDto dto)
        {
            var law = await _context.Laws.FindAsync(id);
            if (law == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = _localizer["LawNotFound"],
                    Data = (object)null
                });

            law.Title = dto.Title;
            law.Version = dto.Version;
            law.IsActive = dto.IsActive;
            law.PublishedDate = dto.PublishedDate;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["LawUpdated"],
                Data = (object)null
            });
        }

        // Delete law
        [HttpDelete("delete-law/{id:guid}")]
        public async Task<IActionResult> DeleteLaw(Guid id)
        {
            var law = await _context.Laws.FindAsync(id);
            if (law == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = _localizer["LawNotFound"],
                    Data = (object)null
                });

            _context.Laws.Remove(law);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["LawDeleted"],
                Data = (object)null
            });
        }
    }
}

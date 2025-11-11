using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using System;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LawController : ControllerBase
    {
        private readonly DbEntity _context;

        public LawController(DbEntity context)
        {
            _context = context;
        }

        // Get all laws
        [HttpGet("all-laws")]
        public async Task<IActionResult> GetAllLaws()
        {
            var laws = await _context.Laws.Include(l => l.Articles).ToListAsync();
            return Ok(laws);
        }

        // Get law by ID
        [HttpGet("law-by-id/{id:guid}")]
        public async Task<IActionResult> GetLawById(Guid id)
        {
            var law = await _context.Laws.Include(l => l.Articles).FirstOrDefaultAsync(l => l.Id == id);
            if (law == null)
                return NotFound(new { success = false, message = "Law not found" });

            return Ok(law);
        }

        // Add new law
        [HttpPost("add-law")]
        public async Task<IActionResult> AddLaw(LawDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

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

            return Ok(new { success = true, message = "Law added successfully", law.Id });
        }

        // Update law
        [HttpPut("update-law/{id:guid}")]
        public async Task<IActionResult> UpdateLaw(Guid id, LawDto dto)
        {
            var law = await _context.Laws.FindAsync(id);
            if (law == null)
                return NotFound(new { success = false, message = "Law not found" });

            law.Title = dto.Title;
            law.Version = dto.Version;
            law.IsActive = dto.IsActive;
            law.PublishedDate = dto.PublishedDate;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Law updated successfully" });
        }

        // ✅ Delete law
        [HttpDelete("delete-law/{id:guid}")]
        public async Task<IActionResult> DeleteLaw(Guid id)
        {
            var law = await _context.Laws.FindAsync(id);
            if (law == null)
                return NotFound(new { success = false, message = "Law not found" });

            _context.Laws.Remove(law);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Law deleted successfully" });
        }
    }
}

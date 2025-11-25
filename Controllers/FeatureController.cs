using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeaturesController : ControllerBase
    {
        private readonly DbEntity _context;
        public FeaturesController(DbEntity context) => _context = context;


        [HttpGet("dashboard/GetFeatures")]
        public async Task<IActionResult> GetFeatures()
        {
            var features = await _context.Features
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Features retrieved successfully",
                Data = features
            });
        }

        [HttpGet("dashboard/GetFeature/{id:int}")]
        public async Task<IActionResult> GetFeature(int id)
        {
            var feature = await _context.Features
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

        [HttpPost("dashboard/CreateFeature")]
        public async Task<IActionResult> CreateFeature([FromBody] FeatureDto dto)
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
            var feature = new Feature
            {
                Name = dto.Name,
                Description = dto.Description,
            };
            _context.Features.Add(feature);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Feature created successfully",
                Data = feature
            });
        }


        [HttpPut("dashboard/UpdateFeature/{id:int}")]
        public async Task<IActionResult> UpdateFeature(int id, [FromBody] FeatureDto dto)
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


            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Feature updated successfully",
                Data = feature
            });
        }


        [HttpDelete("dashboard/DeleteFeature/{id:int}")]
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
}
